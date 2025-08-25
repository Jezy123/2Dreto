using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Pistolero : BasePersonaje
{
    private Rigidbody2D rb;
    public GameObject bulletPrefab;
    public GameObject CohetePrefab;
    public float cronometro;

    public Transform firePoint;
    public float bulletSpeed;

    // Cooldowns y temporizadores para habilidades
    public float cooldownQ = 15f;
    private float tiempoUltimaHabilidadQ = -Mathf.Infinity;

    public float cooldownE = 25f;
    private float tiempoUltimaHabilidadE = -Mathf.Infinity;

    public float cooldownR = 35f;
    private float tiempoUltimaHabilidadR = -Mathf.Infinity;
    public float duracionR = 10f;
    public Vector2 boxSize = new Vector2(0.6f, 1.8f);
    private bool penetracionActiva = false;
    private Animator animator;
    private bool puedeRecibirDanioPinchos = true;

    
    
    // Start is called before the first frame update
    void Start()
    {
    

        DontDestroyOnLoad(gameObject);

        vidaMax = 100;
        vidaActual = 100;
        regeneracionDeVida = 0.5f;
        dano = 5;
        nsaltos = 1;
        nsaltosMax = 1;
        velocidad = 3f;
        oro = 0;
        armadura = 0;
        jumpForce = 13.5f;
        recarga = 1f;
        bulletSpeed = 15f;
        rb = GetComponent<Rigidbody2D>();
        facingRight = true;
        velocidadOriginal = velocidad;
        danoOriginal = dano;
        recargaOriginal = recarga;
        cooldownQ = 15f;
        cooldownE = 25f;
        cooldownR = 35f;
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
    
        cronometro += 1 * Time.deltaTime;
        Regeneracion();

        if (Input.GetKeyDown(KeyCode.A) & facingRight)
        {
            Flip();
            facingRight = false;
        }
        if (Input.GetKeyDown(KeyCode.D) & !facingRight)
        {
            Flip();
            facingRight = true;
        }

        // Habilidad Q
        if (Input.GetKeyDown(KeyCode.Q) && TiempoRestanteHabilidadQ() <= 0)
        {
            tiempoUltimaHabilidadQ = Time.time; // Registrar tiempo de activación
            rb.velocity = new Vector2(velocidad, rb.velocity.y + 15f);
            StartCoroutine(ActivarHabilidadQ());
        }

        // Habilidad E
        if (Input.GetKeyDown(KeyCode.E) && TiempoRestanteHabilidadE() <= 0)
        {
            tiempoUltimaHabilidadE = Time.time; // Registrar tiempo de activación
            HabilidadE();
        }

        // Habilidad R
        if (Input.GetKeyDown(KeyCode.R) && TiempoRestanteHabilidadR() <= 0)
        {
            tiempoUltimaHabilidadR = Time.time;
            StartCoroutine(ActivarHabilidadR());
        }

        float moveX = Input.GetAxis("Horizontal");
        //if (!EnContactoConPared() || (EnContactoConPared() && moveX * DireccionPared() < 0))
        //{
          //  rb.velocity = new Vector2(moveX * velocidad, rb.velocity.y);

        //}
        rb.velocity = new Vector2(moveX * velocidad, rb.velocity.y);
        animator.SetBool("Correr", Mathf.Abs(rb.velocity.x) > 0.05f);

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (!isGrounded) {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, plataformasLayer);

        }

        if (Input.GetButtonDown("Jump") && nsaltos != 0)
        {
            nsaltos -= 1;
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }

        if (isGrounded && rb.velocity.y<=0.01)
        {
            nsaltos = nsaltosMax;
        }

        if (Input.GetMouseButton(0))
        {

            if (cronometro >= recarga)
            {
                Vector2 posicionMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Disparar(posicionMouse);
                cronometro = 0f;
                contadorDisparos++;
                if (contadorDisparos % 10==0)
                {
                    int NCohetes=ContarCohete();
                    DispararCohetes(NCohetes);
                }
            }
        }
        tocoCuerda = Physics2D.OverlapBox(checkCuerda.position, boxSize, 0f, cuerdaLayer);
        if (tocoCuerda)
        {
            // Desactivar la gravedad si está tocando la cuerda
            rb.gravityScale = 0f;
            rb.velocity = new Vector2(rb.velocity.x, Input.GetAxis("Vertical") * velocidad);
            animator.SetBool("SubirCuerda", true);// Detener el movimiento vertical
           
        }
        else
        {
            // Restaurar la gravedad cuando no esté tocando la cuerda
            rb.gravityScale = 2.8f;
            animator.SetBool("SubirCuerda", false);
        }

        tocoPichos = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, pichosLayer);
        if (tocoPichos && puedeRecibirDanioPinchos)
        {
            StartCoroutine(RecibirDanioConCooldown());
        }

    }

    private IEnumerator RecibirDanioConCooldown()
    {
        // Desactiva temporalmente la capacidad de recibir daño
        puedeRecibirDanioPinchos = false;

      
        RecibirDaño(5);
        rb.velocity = new Vector2(rb.velocity.x, 10.5f);
        yield return new WaitForSeconds(0.3f);
        puedeRecibirDanioPinchos = true;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(checkCuerda.position, boxSize);
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }

    void Disparar(Vector2 objetivo)
    {
        if (vidaMax > vidaActual)
        {
          vidaActual += roboDeVida;
        }
        Vector2 direccion = (objetivo - (Vector2)firePoint.position).normalized;
        float angle = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.Euler(0f, 0f, angle));
        Rigidbody2D rbBullet = bullet.GetComponent<Rigidbody2D>();
        
        if (rbBullet != null)
        {
            rbBullet.velocity = direccion * bulletSpeed;
        }
        BalaPrefab balaScript = bullet.GetComponent<BalaPrefab>();
        if (balaScript != null)
        {
            if (penetracionActiva)
            {
                BalaPrefab.penetracion = 5;
            }
            if (Random.value*100 <= criticoProb)
            {
                BalaPrefab.dano = dano * 2;
                BalaPrefab.critico = true;
               
            }
            else
            {
                BalaPrefab.critico = false;
                BalaPrefab.dano = dano;
            }
        }
    }

    void HabilidadQ()
    {
        for (float angle = 0; angle < 360; angle += 10f) // Disparar cada 45 grados
        {
            float radian = angle * Mathf.Deg2Rad;
            Vector2 objetivo = new Vector2(Mathf.Cos(radian), Mathf.Sin(radian)) * 10f + (Vector2)firePoint.position;
            Disparar(objetivo);
        }
    }

    IEnumerator ActivarHabilidadQ()
    {
        yield return new WaitForSeconds(0.5f); // Esperar 0.5 segundos
        HabilidadQ(); // Llamar a la habilidad
    }

    //HAbildad de penetracion de balas
    void HabilidadE()
    {
        Debug.Log("Habilidad E activada!");
        penetracionActiva = true;
        StartCoroutine(RevertirE());


    }
    IEnumerator RevertirE()
    {
        yield return new WaitForSeconds(5f);

        penetracionActiva = false;

    }

    //Sobre Carga

    IEnumerator ActivarHabilidadR()
    {

        recarga *= 0.5f;
        velocidad *= 1.5f;
        dano *= 2;
        // Lógica durante la activación
        float tiempoInicio = Time.time;
        while (Time.time < tiempoInicio + duracionR)
        {
            // Efecto activo, puedes añadir lógica adicional aquí
            yield return null;
        }

        recarga = recargaOriginal;
        velocidad = velocidadOriginal;
        dano = danoOriginal;
     
    }

    void DispararCohetes(int NCohetes)
    {
        for(int i=0;i<NCohetes;i++)
        {
            GameObject cohete =Instantiate(CohetePrefab, firePoint.position, Quaternion.Euler(0f, 0f, 0));
        }
    }

     public float TiempoRestanteHabilidadQ()
    {
        return Mathf.Max(0, cooldownQ - (Time.time - tiempoUltimaHabilidadQ));
    }

     public float TiempoRestanteHabilidadE()
    {
        return Mathf.Max(0, cooldownE - (Time.time - tiempoUltimaHabilidadE));
    }

     public float TiempoRestanteHabilidadR()
    {
        return Mathf.Max(0, cooldownR - (Time.time - tiempoUltimaHabilidadR));
    }

   
}
