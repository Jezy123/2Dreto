using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlataformaPasable : MonoBehaviour
{
    private Collider2D plataforma;
    public GameObject jugador;

    void Start()
    {
        plataforma = GetComponent<Collider2D>();
        jugador = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        if (jugador.transform.position.y < transform.position.y)
        {
            // Si el jugador está debajo de la plataforma, desactivar colisión
            Physics2D.IgnoreCollision(jugador.GetComponent<Collider2D>(), plataforma, true);
        }
        else
        {
            // Si está arriba, activar colisión
            Physics2D.IgnoreCollision(jugador.GetComponent<Collider2D>(), plataforma, false);
        }
    }
}
