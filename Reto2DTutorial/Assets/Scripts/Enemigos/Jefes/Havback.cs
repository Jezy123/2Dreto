using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Havback : Enemigo
{

    public Collider2D ataqueDerechaCollider;
    public Collider2D ataqueIzquierdaCollider;
    public Collider2D ataqueArribaCollider;

    private float cronometro = 0f;
    private int direccionActual = 0;
    private Vector2 direccionEmpuje;
    // Start is called before the first frame update
    void Start()
    {
        ataqueDerechaCollider = transform.Find("AtaqueDerecha").GetComponent<Collider2D>();
        ataqueIzquierdaCollider = transform.Find("AtaqueIzquierda").GetComponent<Collider2D>();
        ataqueArribaCollider = transform.Find("AtaqueArriba").GetComponent<Collider2D>();

        objetivo = GameObject.FindWithTag("Player");
        vida = 500 + (nivel * 50);
        dano = 10 + (nivel * 5);
        DesactivarTodosLosColliders();
    }
    void Update()
    {
        // Actualizar el cronómetro
        cronometro += Time.deltaTime;

        // Si el tiempo entre ataques se cumple, realizar el ataque
        if (cronometro >= tiempoEntreAtaques)
        {
            RealizarAtaque();
            cronometro = 0f; // Reiniciar el cronómetro
        }
    }

    private void RealizarAtaque()
    {
        
        DesactivarTodosLosColliders();
        switch (direccionActual)
        {
            case 0: // Derecha
                ataqueDerechaCollider.enabled = true;
                break;
            case 1: // Izquierda
                ataqueIzquierdaCollider.enabled = true;
                break;
            case 2: // Arriba
                ataqueArribaCollider.enabled = true;
                break;
        }

        // Cambiar a la siguiente dirección
        direccionActual = (direccionActual + 1) % 3;
        Invoke(nameof(DesactivarTodosLosColliders), 0.5f); // 0.5 segundos de duración del ataque
    }

    public void SaltoEscompros()
    {

    }

    public void Carga()
    {

    }
    public void AtacarHaciaDerecha()
    {
        DesactivarTodosLosColliders(); 
        ataqueDerechaCollider.enabled = true;
     
        Invoke("DesactivarTodosLosColliders", 0.5f); //
    }

    public void AtacarHaciaIzquierda()
    {
        DesactivarTodosLosColliders();
        ataqueIzquierdaCollider.enabled = true;
        Invoke("DesactivarTodosLosColliders", 0.5f);
    }

    public void AtacarHaciaArriba()
    {
        DesactivarTodosLosColliders();
        ataqueArribaCollider.enabled = true;
        Invoke("DesactivarTodosLosColliders", 0.5f);
    }

    private void DesactivarTodosLosColliders()
    {
        // Desactivar todos los colliders de ataque
        if (ataqueDerechaCollider != null) ataqueDerechaCollider.enabled = false;
        if (ataqueIzquierdaCollider != null) ataqueIzquierdaCollider.enabled = false;
        if (ataqueArribaCollider != null) ataqueArribaCollider.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            BasePersonaje jugador = other.GetComponent<BasePersonaje>();
            Rigidbody2D rbJugador = jugador.GetComponent<Rigidbody2D>();

            if (jugador != null)
            {
                jugador.RecibirDaño(20);
                StartCoroutine(EmpujarJugador(rbJugador));  // Llamada al Coroutine para empujar
            }
        }
    }
    private IEnumerator EmpujarJugador(Rigidbody2D rbJugador)
    {
        float tiempoEmpuje = 0.1f;

        // Declarar direccionEmpuje fuera de los bloques if-else
        Vector2 direccionEmpuje = Vector2.zero;

        // Determinar la dirección del empuje según la variable direccionActual
        if (direccionActual == 1)
        {
            direccionEmpuje = new Vector2(50f, 5f);  // Empuje hacia la derecha y ligeramente hacia arriba
        }
        else if (direccionActual == 2)
        {
            direccionEmpuje = new Vector2(-50f, 5f);  // Empuje hacia la izquierda y ligeramente hacia arriba
        }
        else
        {
            direccionEmpuje = new Vector2(0f, 25f);  // Empuje hacia arriba
        }

        float tiempoPasado = 0f;
        while (tiempoPasado < tiempoEmpuje)
        {
            // Modificamos la velocidad directamente para empujar al jugador
            rbJugador.velocity = new Vector2(direccionEmpuje.x, direccionEmpuje.y);

            tiempoPasado += Time.deltaTime;
            yield return null;  // Espera hasta el siguiente frame
        }

        // Reseteamos la velocidad a la normal cuando termine el empuje
        rbJugador.velocity = new Vector2(0f, rbJugador.velocity.y);  // Mantiene la velocidad vertical para evitar caídas instantáneas
    }



}
