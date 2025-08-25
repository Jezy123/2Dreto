using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Murcielago : Enemigo
{
    float flotacion;
    // Inicialización
    void Start()
    {
        nivel = 1;
        vida = 20+ (nivel*2);
        dano = 15+ (nivel);
        velocidad = 4f;
        rangoDeDeteccion = 15f;
        objetivo = GameObject.FindWithTag("Player");
        rangoDeAtaque = 0.8f;
        tiempoEntreAtaques = 0f;
        rb = GetComponent<Rigidbody2D>();

        if (objetivo != null)
        {
            Collider2D[] enemigoColliders = GetComponents<Collider2D>();
            Collider2D[] jugadorColliders = objetivo.GetComponents<Collider2D>();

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
    void LateUpdate()
    {
        flotacion = Mathf.Sin(Time.time * 4f) * 1f;
        FollowFlotando(flotacion);
    }

    // Sobrescribir la lógica de muerte si es necesario
    protected override void Morir()
    {
 
        base.Morir(); // Llama a la lógica base para destruir el objeto
    }
}
