using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slime : Enemigo
{
    private Animator animator;
    private Vector3 posicionInicial;
    private bool estaSubiendoSlime;
    // Inicialización
    void Start()
    {
        animator = GetComponentInChildren<Animator>();  // Cambiado para obtener el Animator del hijo

        vida = 20+ (nivel*2);
        dano = 5+ nivel;
        velocidad = 1.5f + (nivel / 5f);
        rangoDeDeteccion = 10f;
        objetivo = GameObject.FindWithTag("Player");
        rangoDeAtaque = 1.4f;
        estaAtacando = false;
        cronometroAtaque=0;
        tiempoEntreAtaques = 1.1f;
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
        if (!estaAtacando)
        {
            Follow();  // El slime sigue al jugador
            animator.SetBool("Ataque", false);  // Desactivar animación de ataque
        }
        else
        {
            Atacar();
            if (cronometroAtaque > 0.55f && cronometroAtaque < 0.65f)
            {
                rb.velocity = new Vector2(0f, 8f);
            }
            animator.SetBool("Ataque", true);

        }

    }

    protected override void Morir()
    {
 
        base.Morir(); 
    }
}
