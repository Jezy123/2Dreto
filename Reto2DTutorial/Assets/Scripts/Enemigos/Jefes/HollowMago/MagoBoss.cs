using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagoBoss : Enemigo
{
    // Start is called before the first frame update
    public GameObject projectilePrefab;
    public GameObject projectileSeguirPrefab;
    public GameObject portalPrefab;
    private bool presentacionHecha;
    private Vector2[] posicionesPosibles = 
    {
        new Vector2(76, -44.5f),
        new Vector2(76f, -40f),
        new Vector2(83.5f, -40f),
        new Vector2(68f,-40f)
    };
    private bool reinicio;
    private bool reinicio2;
    private Animator animator;
    public Transform jugador;
    public float vidaMax;
    private Collider2D collider;
    void Awake()
    {
        collider = GetComponent<Collider2D>();

        // Desactivamos el collider al principio
        if (collider != null)
        {
            collider.enabled = false;
        }
        reinicio = true;
        reinicio2 = true;
        jugador = GameObject.FindWithTag("Player").transform;
        animator = GetComponent<Animator>();
        vida = 1400 +(nivel*40);
        vidaMax = 1400 + (nivel * 40);
        presentacionHecha = false;
        if (objetivo != null)
        {
            Collider2D[] enemigoColliders = GetComponents<Collider2D>();
            Collider2D[] jugadorColliders = jugador.GetComponents<Collider2D>();

            foreach (var enemigoCollider in enemigoColliders)
            {
                foreach (var jugadorCollider in jugadorColliders)
                {
                    Physics2D.IgnoreCollision(enemigoCollider, jugadorCollider);
                    
                }
            }
        }
    }

    // Update is called once per frame
    void Update(){
       
        if (presentacionHecha)
        {
            float amplitud = 0.5f; // Altura máxima del movimiento
            float frecuencia = 1f; // Velocidad del movimiento
            transform.position += new Vector3(0, Mathf.Sin(Time.time * frecuencia) * amplitud * Time.deltaTime, 0);

            if (jugador != null)
            {
                // Calculamos la dirección hacia el jugador
                Vector3 direccionJugador = jugador.position - transform.position;

                // Si el jugador está a la izquierda del objeto, hacemos un flip
                if (direccionJugador.x < 0)
                {
                    // Invertimos la escala en X (flip)
                    transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                }
                else
                {
                    // Mantenemos la escala normal
                    transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                }
            }

            if (vida / vidaMax > 0.7f)
            {
                //FaseDeAtaque1();
                FaseDeAtaque1();
            }
            else if (vida / vidaMax > 0.5f)
            {
                if (reinicio)
                {
                    animator.SetBool("Ataque1", false);
                    animator.SetBool("Tp", false);
                    reinicio = false;
                }
                FaseDeAtaque2();
            }
            else if (vida / vidaMax > 0.3f) 
            {
             
                if (reinicio2)
                {
                    animator.SetBool("Ataque1", false);
                    animator.SetBool("Tp", false);
                    animator.SetBool("AtaqueCuerpo", false);
                    animator.SetBool("Ataque2", false);
                    reinicio2 = false;
                }
                FaseDeAtaque3();
            }
        }
        else
        {
            Presentar();
        }
      
    }
    private float presentacion;
    public void Presentar()
    {
        presentacion += Time.deltaTime;
        //hace algo de animacion chula
        if (presentacion > 5f) { presentacionHecha = true; collider.enabled = true; }
    }
    
    public void LanzarBolaDeFuego()
    {
       Instantiate(projectilePrefab, transform.position, Quaternion.identity);
    }
    
    public void Teleportar(int pos)
    {
      
        transform.position = posicionesPosibles[pos];
    }

    private int nAtaques;
    private int posicionNueva;
    private int posicionAnterior;
    private float cronometroAtaquePatron1;

    void GenerarNuevaPosicion()
    {
        do
        {
            posicionNueva = Random.Range(0, 4); // Generar un número entre 0 y 2 (3 no incluido)
        } while (posicionNueva == posicionAnterior); // Repetir si es igual al anterior

        posicionAnterior = posicionNueva; // Actualizar el valor anterior
        Debug.Log("Nueva posición: " + posicionNueva);
    }
    private void FaseDeAtaque1()
    {
        cronometroAtaquePatron1 += Time.deltaTime;
        if (cronometroAtaquePatron1 >= 0.3f && nAtaques==0)
        {
            animator.SetBool("Ataque1", true);
        }
        if (cronometroAtaquePatron1 >= 1.2 && nAtaques < 1)
        {
            LanzarBolaDeFuego();
            nAtaques++;
        }
        if (cronometroAtaquePatron1 >= 1.4 && nAtaques<2)
        {
            LanzarBolaDeFuego();
            nAtaques++;
        }
        if (cronometroAtaquePatron1 >= 1.6 && nAtaques < 3)
        {
            LanzarBolaDeFuego();
            nAtaques++;
        }
        if (cronometroAtaquePatron1 >= 1.6 && nAtaques < 4)
        {
            LanzarBolaDeFuego();
            nAtaques++;
        }
        if (cronometroAtaquePatron1 >= 1.8 && nAtaques < 5)
        {
            LanzarBolaDeFuego();
            nAtaques++;
        }
        if (cronometroAtaquePatron1 >= 2 && nAtaques<6)
        {
            LanzarBolaDeFuego();
            nAtaques++;
            animator.SetBool("Ataque1", false);
            animator.SetBool("Tp", true);
        }
        if (cronometroAtaquePatron1 >= 3.5f && nAtaques < 7)
        {
            Teleportar(posicionNueva);
            nAtaques++;
            animator.SetBool("Tp", false);
        }
        if (cronometroAtaquePatron1 >= 5)
        {
         
            nAtaques = 0;
            cronometroAtaquePatron1 = 0;
            GenerarNuevaPosicion();
        }
    
    }


    private float cronometroAtaquePatron2;
    private List<Vector2> posicionesPosiblesPortales = new List<Vector2>
    {
        new Vector2(38f, -72f),
        new Vector2(50.5f, -72f),
        new Vector2(27.5f, -70f),
        new Vector2(27.5f, -65f),
        new Vector2(27.5f, -60f),
        new Vector2(33f, -60f),
        new Vector2(44.5f, -60f),
        new Vector2(55.5f, -60f),
        new Vector2(61.5f, -60f),
        new Vector2(61.5f, -65f),
        new Vector2(61.5f, -70f),
        new Vector2(52.5f, -65f),
        new Vector2(36.5f, -65f)
    };
    private int nPortales;
    private List<Vector2> posicionesDisponibles = new List<Vector2>();
    private int nAtaques2;
    void FaseDeAtaque2()
    {
        cronometroAtaquePatron2 += Time.deltaTime;

        // Solo instanciar un portal si no se han instanciado 6 aún
        if (cronometroAtaquePatron2 >= 0.35f && nPortales < 8)
        {
            // Si no se ha inicializado posicionesDisponibles, lo hacemos al principio
            if (posicionesDisponibles.Count == 0)
            {
                posicionesDisponibles = new List<Vector2>(posicionesPosiblesPortales);
            }

            int indexAleatorio = Random.Range(0, posicionesDisponibles.Count);
            Vector2 posicionAleatoria = posicionesDisponibles[indexAleatorio];
            posicionesDisponibles.RemoveAt(indexAleatorio);  // Eliminar la posición seleccionada

            // Instanciar el portal
            GameObject portal = Instantiate(portalPrefab, posicionAleatoria, Quaternion.identity);

        
            Vector2 direccionHaciaJugador = (jugador.position - portal.transform.position).normalized;

     
            float angulo = Mathf.Atan2(direccionHaciaJugador.y, direccionHaciaJugador.x) * Mathf.Rad2Deg;

            // Aplicar la rotación al portal
            portal.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angulo));

            nPortales++;

            cronometroAtaquePatron2 = 0f;  // Resetear el cronómetro para crear el siguiente portal después de 0.1s
        }
        if (cronometroAtaquePatron2 >= 10f && nAtaques2==0)
        {
            nAtaques2++;
            animator.SetBool("Tp", true);
        }
        if (cronometroAtaquePatron2 >= 12.2f && nAtaques2==1)
        {
            nAtaques2++;
            transform.position = transform.position - new Vector3(0, 30f,0);
            animator.SetBool("Tp", false);
        }
        if (cronometroAtaquePatron2 >= 15f && nAtaques2 == 2)
        {
            nAtaques2++;
            transform.position = jugador.transform.position + new Vector3(0,1f,0);
            animator.SetBool("AtaqueCuerpo", true);
        }
        if (cronometroAtaquePatron2 >= 15.6f && nAtaques2 == 3)
        {
            nAtaques2++;
            animator.SetBool("AtaqueCuerpo", false);
            nAtaques++;
            if (Vector2.Distance(transform.position, jugador.position) < 1f)  // Ajusta el valor 1f según el alcance del ataque
            {
                // Aplica el daño al jugador
                BasePersonaje personaje = jugador.GetComponent<BasePersonaje>(); // Asegúrate de que el jugador tenga este script
                if (personaje != null)
                {
                    personaje.RecibirDaño(20);
                    jugador.transform.position += new Vector3(0, 0.5f, 0);

                }
            }
        }
        if (cronometroAtaquePatron2 >= 16f)
        {
            Vector3 destino = posicionesPosibles[0];
            transform.position = Vector3.Lerp(transform.position, destino, 3f * Time.deltaTime);
        }
        if(cronometroAtaquePatron2 >=20f && nAtaques2 == 4)
        {
        
            animator.SetBool("Ataque1", true);
            nAtaques2++;
        }
        if (cronometroAtaquePatron2 >= 20.5f && nAtaques2 == 5)
        {
            LanzarBolaDeFuego();

            nAtaques2++;
        }
        if (cronometroAtaquePatron2 >= 21f && nAtaques2 == 6)
        {
            LanzarBolaDeFuego();

            nAtaques2++;
        }
        if (cronometroAtaquePatron2 >= 21.5f && nAtaques2 == 7)
        {
            LanzarBolaDeFuego();
            animator.SetBool("Ataque1", false);
            nAtaques2++;
        }

        // Reiniciar la fase después de 10 segundos
        if (cronometroAtaquePatron2 > 25f)
        {
                nAtaques2 = 0;
            cronometroAtaquePatron2 = 0f;
            nPortales = 0;  // Reiniciar el contador de portales
            posicionesDisponibles.Clear();  // Limpiar la lista de posiciones disponibles
        }
    }
    public float cronometroAtaquePatron3;
    private int nAtaques3=0;
    void FaseDeAtaque3()
    {
        cronometroAtaquePatron3 += Time.deltaTime;
        if (cronometroAtaquePatron3>=1f && nAtaques3 == 0)
        {
            animator.SetBool("Ataque2", true);
            nAtaques3++;
        }
        if(cronometroAtaquePatron3 >= 3f && nAtaques3 == 1)
        {
            
            Instantiate(projectileSeguirPrefab, transform.position, Quaternion.identity);
            nAtaques3++;

        }
        if (cronometroAtaquePatron3 >= 6f && nAtaques3 == 2)
        {

            Instantiate(projectileSeguirPrefab, transform.position, Quaternion.identity);
            nAtaques3++;

        }
        if (cronometroAtaquePatron3 >= 9f && nAtaques3 == 3)
        {

            Instantiate(projectileSeguirPrefab, transform.position, Quaternion.identity);
            nAtaques3++;

        }
        if (cronometroAtaquePatron3 >= 12f && nAtaques3 == 4)
        {

            Instantiate(projectileSeguirPrefab, transform.position, Quaternion.identity);
            nAtaques3++;
            animator.SetBool("Ataque2", false);
            animator.SetBool("Tp", true);

        }
        if (cronometroAtaquePatron3 >= 13.2f && nAtaques3 == 5)
        {
            nAtaques3++; 
            transform.position = transform.position - new Vector3(0, 30f, 0); 
            animator.SetBool("Tp", false); 
        }


        if (cronometroAtaquePatron3 >= 15f && nAtaques3 == 6)
        {
            nAtaques3++;
            transform.position = jugador.transform.position + new Vector3(0, 1f, 0);
            animator.SetBool("AtaqueCuerpo", true);
        }

        if (cronometroAtaquePatron3 >= 15.7f && nAtaques3 == 7)
        {
            nAtaques3++; 
            animator.SetBool("AtaqueCuerpo", false); 
            if (Vector2.Distance(transform.position, jugador.position) < 1.5f) 
            {
                BasePersonaje personaje = jugador.GetComponent<BasePersonaje>(); 
                if (personaje != null)
                {
                    personaje.RecibirDaño(15); 
                    jugador.transform.position += new Vector3(0, 0.5f, 0); 
                }
            }
        }

    
        if (cronometroAtaquePatron3 >= 16f && nAtaques3 == 8)
        {
            Vector3 destino = posicionesPosibles[0];
            transform.position = Vector3.Lerp(transform.position, destino, 2f * Time.deltaTime); 
        }
        if (cronometroAtaquePatron3 >= 18f)
        {
            cronometroAtaquePatron3 = 0;
            nAtaques3 = 0;
        }
    }

}



