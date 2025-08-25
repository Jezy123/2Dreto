using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemigo : MonoBehaviour
{
    public int vida;
    public int nivel;
    public int dano;
    public float velocidad;
    public GameObject objetivo;
    public float rangoDeDeteccion ;
    public float rangoDeAtaque;
    public bool estaAtacando;
    public float tiempoEntreAtaques = 2f; 
    public float cronometroAtaque = 0f;
    private BasePersonaje personajeObjetivo;
    public GameObject efectoParticulas;
    public GameObject prefabCoheteAmor;
    public GameObject disparo;
    protected Rigidbody2D rb;
    private bool enRampa;

    public virtual void TakeDamage(int damage)
    {
        vida -= damage;
      
        if (vida <= 0)
        {
            Morir();
        }
    }
    
    // Método común para morir
    protected virtual void Morir()
    {
        efectoParticulas = Resources.Load<GameObject>("Prefabs/Efectos/ParticulasMuerte");
        personajeObjetivo = FindObjectOfType<BasePersonaje>();
        personajeObjetivo.SumarOro(15);
        Debug.Log($"{gameObject.name} ha muerto!");
        Instantiate(efectoParticulas, transform.position, Quaternion.identity);

        Destroy(gameObject); // Destruir el objeto enemigo
        var nRubiAfilado = personajeObjetivo.ContarRubiAfilado(); 
        if (nRubiAfilado > UnityEngine.Random.Range(0, 50))
        {
            
            personajeObjetivo.vidaMax += 10;
        }
        var nAmorCohete = personajeObjetivo.ContarCoheteAmor();
        prefabCoheteAmor = Resources.Load<GameObject>("Prefabs/MisilAmor");

        // Comprobar si el número de cohetes de amor no es cero
        if (nAmorCohete != 0)
        {
            // Instanciar el prefab
            GameObject misilInstanciado = Instantiate(prefabCoheteAmor, transform.position, Quaternion.identity);

            // Modificar el campo 'dano' del misil instanciado
            MisilControladorAmor misilScript = misilInstanciado.GetComponent<MisilControladorAmor>();
            if (misilScript != null)
            {
                misilScript.dano = nAmorCohete * 10;
            }
        }

    }

    protected void Follow()
    {
        if (objetivo != null)
        {

            float distancia = Vector2.Distance(transform.position, objetivo.transform.position);
            Vector2 direccion = (objetivo.transform.position - transform.position).normalized;
            Vector2 direccionFrente = transform.localScale.x < 0 ? Vector2.right : Vector2.left;
            RaycastHit2D hitCabeza = Physics2D.Raycast(transform.position + new Vector3(0f, 1f, 0f), direccionFrente, 1f, LayerMask.GetMask("Ground"));
            RaycastHit2D hitBase = Physics2D.Raycast(transform.position, direccionFrente, 1f, LayerMask.GetMask("Ground"));
            

 

            if (hitBase.collider != null && hitCabeza.collider == null)
            {
                    enRampa = true;
            }
            else
            {
                enRampa = false;
      
            }

            if (distancia <= rangoDeDeteccion && distancia >= rangoDeAtaque-0.3f)
            {
                if (direccion.x > 0)
                {
                    transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                }
                else if (direccion.x < 0)
                {
    
                    transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                }
                if (enRampa)
                {
                    Vector2 direccionRampa = new Vector2(direccion.x, Mathf.Abs(direccion.x)).normalized;
                    Vector2 fuerzaRampa = new Vector2(direccion.x, 1.35f).normalized * (velocidad+1);
                    rb.AddForce(fuerzaRampa, ForceMode2D.Force);

                }
                else
                {
                    transform.position += new Vector3(direccion.x, 0f, 0f) * velocidad * Time.deltaTime;
                }

               

                cronometroAtaque = 0f;
            }
            else if (distancia <= rangoDeAtaque)
            {
                estaAtacando = true;
            }
        }
    }
    
    //Ataque enemigo
    protected virtual void Atacar(){
        if (objetivo != null)
        {
            cronometroAtaque += Time.deltaTime;
            float distancia = Vector2.Distance(transform.position, objetivo.transform.position);
            if (cronometroAtaque >= tiempoEntreAtaques)
            {
                BasePersonaje personajeObjetivo = objetivo.GetComponent<BasePersonaje>();
                if (distancia <= rangoDeAtaque)
                {
                    Debug.Log("Recibe Ataque");
                    personajeObjetivo.RecibirDaño(dano);
                }

                cronometroAtaque = 0f;
                TerminarAtaque();
            }
        }

    }
    protected virtual void Disparar()
    {
        if (objetivo != null)
        {
            disparo = Resources.Load<GameObject>("Prefabs/Enemigos/DisparoEnemigo");
            cronometroAtaque += Time.deltaTime;

            if (cronometroAtaque >= tiempoEntreAtaques)
            {
                GameObject bulletEnemigo = Instantiate(disparo, transform.position, Quaternion.identity);
                DisparoEnemigo balaScript = bulletEnemigo.GetComponent<DisparoEnemigo>();
                if (balaScript != null)
                {
                    Vector2 direccion = (objetivo.transform.position - transform.position).normalized;
                    if (direccion.x > 0)
                    {
                        // Si la dirección es hacia la derecha
                        transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
              
                    }
                    else if (direccion.x < 0)
                    {
                        // Si la dirección es hacia la izquierda
                        transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                        balaScript.velocidad = -1 * balaScript.velocidad;
                    }
   
                    balaScript.dano = 10 + (nivel * 2);
                }
                cronometroAtaque = 0;
                TerminarAtaque();

            }
           
        }
    }


    private bool estaSubiendo = false;  
    private float tiempoSubida = 0f; 
    public float duracionSubida = 1f;
    protected void FollowFlotando(float flotacion)
    {
        if (objetivo != null)
        {
            float distancia = Vector2.Distance(transform.position, objetivo.transform.position);
            if (estaSubiendo)
            {

                transform.position += new Vector3(0f, 5f, 0f) * Time.deltaTime;
                tiempoSubida += Time.deltaTime;


                if (tiempoSubida >= duracionSubida)
                {
                    estaSubiendo = false;
                    tiempoSubida = 0f;
                }
            }
            else
            {
                if (distancia <= rangoDeDeteccion && distancia >= rangoDeAtaque - 0.2f)
                {

                    Vector2 direccion = (objetivo.transform.position - transform.position).normalized;

                    if (direccion.x > 0)
                    {

                        transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                    }
                    else if (direccion.x < 0)
                    {

                        transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                    }

                    Vector3 movimiento = new Vector3(direccion.x, direccion.y + flotacion, 0f) * velocidad * Time.deltaTime;
                    transform.position += movimiento;

                }
                else if (distancia <= rangoDeAtaque)
                {
                    Atacar();
                    estaSubiendo = true;
                }
            }
        }
    }

    private void TerminarAtaque()
    {
        estaAtacando = false; // Permitir movimiento nuevamente
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Verificar si el otro objeto tiene el tag "Enemigo"
        if (collision.gameObject.CompareTag("Enemigo"))
        {
            // Obtener los coliders de ambos objetos
            Collider2D thisCollider = GetComponent<Collider2D>();
            Collider2D otherCollider = collision.collider;

            // Ignorar la colisión entre ellos
            Physics2D.IgnoreCollision(thisCollider, otherCollider);
        }
    }


}
