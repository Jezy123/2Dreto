using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisparoEnemigo : MonoBehaviour
{
    public float velocidad = 15f;
    private BasePersonaje personajeObjetivo;// Velocidad del disparo
    public int dano;
    private Vector2 posicionInicial;
    public float distanciaMaxima = 15f;

    void Start()
    {
        // Guardar la posici�n inicial al disparar
        posicionInicial = transform.position;
    }


    void Update()
    {
        // Mover el disparo hacia adelante en la direcci�n local
        transform.Translate(Vector2.right * velocidad * Time.deltaTime);
        if (Vector2.Distance(posicionInicial, transform.position) >= distanciaMaxima)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Verificar si el disparo colisiona con el Player o Ground

        if (collision.CompareTag("Player"))
        {
            personajeObjetivo = FindObjectOfType<BasePersonaje>();
            personajeObjetivo.RecibirDaño(dano);
            Destroy(gameObject);

        }
        if (collision.CompareTag("Suelo"))
        {
            Destroy(gameObject);
        }
    }
}
