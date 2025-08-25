using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProyectilBoss : MonoBehaviour
{
    public float velocidad ; 
    public int dano; 
    private Vector2 posicionInicial;
    public float distanciaMaxima;
    private Vector2 direccion; 

    // Referencia al objetivo
    private Transform personajeObjetivo;
    public LayerMask groundLayer;


    void Start()
    {
        velocidad = 15f;
        dano = 25;
        distanciaMaxima = 25f;
        // Guardar la posición inicial al disparar
        posicionInicial = transform.position;

        // Encontrar al jugador (asegúrate de que el jugador tenga la etiqueta "Player")
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null)
        {
            personajeObjetivo = jugador.transform;
            direccion = (personajeObjetivo.position - transform.position).normalized;
            float angle = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
        else
        {
            // Si no se encuentra el jugador, destruye el proyectil
            Debug.LogWarning("No se encontró al jugador.");
            Destroy(gameObject);
        }
    }

    void Update()
    {
        // Mover el proyectil en la dirección calculada
        transform.position += (Vector3)direccion * velocidad * Time.deltaTime;

        // Destruir el proyectil si supera la distancia máxima
        if (Vector2.Distance(posicionInicial, transform.position) >= distanciaMaxima)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Comprobar si colisiona con el jugador
        if (collision.CompareTag("Player") || collision.CompareTag("Suelo") )
        {
            // Aplicar daño al jugador (asegúrate de que el jugador tenga un script que maneje el daño)
            BasePersonaje personaje = collision.GetComponent<BasePersonaje>();
            if (personaje != null)
            {
                personaje.RecibirDaño(dano);
            }

            // Destruir el proyectil tras impactar
            Destroy(gameObject);
        }
        if (((1 << collision.gameObject.layer) & groundLayer) != 0)
        {
            Destroy(gameObject); 
        }
    }
}
