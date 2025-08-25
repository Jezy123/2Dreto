using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasijaPistolera : Enemigo
{
    // Start is called before the first frame update
    private Animator animator;
 
    float reduccionPorNivel = 0.1f;
    void Start()
    {
        nivel = 1;
        vida = 40 + (nivel);
        dano = 5 + (nivel*2);
        velocidad = 2.5f + (nivel / 7f);
        rangoDeDeteccion = 18f;
        objetivo = GameObject.FindWithTag("Player");
        rangoDeAtaque = 15f;
        estaAtacando = false;
        cronometroAtaque =0f;
        tiempoEntreAtaques = 0.5f+ Mathf.Abs(2-nivel*reduccionPorNivel);
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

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
            float distancia = Vector2.Distance(transform.position, objetivo.transform.position);
            if(distancia > rangoDeDeteccion)
            {
                animator.SetBool("Seguir", false);
                animator.SetBool("Atacar", false);
            }
            else
            {
                Follow();
                animator.SetBool("Seguir", true);
                animator.SetBool("Atacar", false);
            }
           


        }
        else
        {
            Disparar();
            animator.SetBool("Atacar", true);
        }

    }
}
