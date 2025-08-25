using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProyectilSeguirBoss : MonoBehaviour
{
    public float velocidad = 15f;           // Velocidad del proyectil
    public int dano = 25;                   // Daño que causa el proyectil
    private Vector2 posicionInicial;        // Posición inicial del proyectil
    public float distanciaMaxima = 25f;     // Distancia máxima que puede recorrer el proyectil
    private Vector2 direccion;              // Dirección de movimiento del proyectil

    // Referencia al objetivo (jugador)
    private Transform personajeObjetivo;
    public LayerMask groundLayer;           // Para colisiones con el suelo

    private Vector2 direccionActual;        // Dirección actual del proyectil
    public float velocidadGiro = 3f;        // Velocidad con la que gira hacia el objetivo

    private float cuenta = 0f;              // Contador para la duración del proyectil

    void Start()
    {
        // Guardamos la posición inicial al disparar
        posicionInicial = transform.position;
        velocidad = 5f;
        dano = 15;
        cuenta = 0;

        // Encontrar al jugador (asegúrate de que tenga la etiqueta "Player")
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null)
        {
            personajeObjetivo = jugador.transform; // Asignamos la referencia al jugador
        }
        else
        {
            // Si no se encuentra el jugador, destruimos el proyectil
            Debug.LogWarning("No se encontró al jugador.");
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (personajeObjetivo != null)
        {
            // Calculamos la dirección hacia el jugador
            Vector2 direccionHaciaJugador = (personajeObjetivo.position - transform.position).normalized;

            // Gradualmente ajustamos la dirección actual hacia la dirección del jugador
            direccionActual = Vector2.Lerp(direccionActual, direccionHaciaJugador, velocidadGiro * Time.deltaTime).normalized;

            // Movemos el proyectil en la dirección calculada
            transform.position += (Vector3)direccionActual * velocidad * Time.deltaTime;

            // Calculamos el ángulo de rotación para que el proyectil se oriente hacia el jugador
            float angle = Mathf.Atan2(direccionActual.y, direccionActual.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        // Destruir el proyectil después de un tiempo determinado
        cuenta += Time.deltaTime;
        if (cuenta > 5f) { Destroy(gameObject); };
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Comprobamos si colisiona con el jugador o el suelo
        if (collision.CompareTag("Player"))
        {
            // Si colisiona con el jugador, le aplicamos daño
            BasePersonaje personaje = collision.GetComponent<BasePersonaje>();
            if (personaje != null)
            {
                personaje.RecibirDaño(dano);
            }

            // Destruimos el proyectil tras impactar
            Destroy(gameObject);
        }
        else if (((1 << collision.gameObject.layer) & groundLayer) != 0)
        {
            // Si el proyectil toca el suelo (según el Layer Mask), se destruye
            Destroy(gameObject);
        }
    }
}
