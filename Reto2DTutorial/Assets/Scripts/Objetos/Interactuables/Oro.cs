using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Oro : MonoBehaviour
{
    private BasePersonaje personajeObjetivo;
    
    public float amplitud = 0.2f; // Cuánto sube y baja
    public float velocidad = 2f; // Qué tan rápido se mueve

    private Vector3 posicionInicial;

    void Start()
    {
        GameObject jugador = GameObject.FindWithTag("Player");
        if (jugador != null)
        {
            personajeObjetivo = jugador.GetComponent<BasePersonaje>();
        }

        posicionInicial = transform.position; // Guarda la posición inicial
    }

    void Update()
    {
        // Movimiento suave arriba y abajo
        transform.position = posicionInicial + new Vector3(0, Mathf.Sin(Time.time * velocidad) * amplitud, 0);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (personajeObjetivo != null)
            {
                personajeObjetivo.SumarOro(100);
                Destroy(gameObject); // Destruye el oro tras recogerlo
            }
        }
    }
}
