using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeGigante : Enemigo
{
    // Start is called before the first frame update
    private bool presentacion;
    private float fuerzaSalto = 10f;  // Fuerza con la que el personaje salta
    private float tiempoDeSalto = 1f;
    private float cronometroAtaqueSaltos;
    public GameObject portalPrefab;


    void Start()
    {
        vida = 100;
        dano = 10;
        rb = GetComponent<Rigidbody2D>();
        objetivo = GameObject.FindWithTag("Player");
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
    private void Update()
    {
        float distanciaAlJugador = Vector2.Distance(transform.position, objetivo.transform.position);
        if (distanciaAlJugador < 15f)
        {
            SaltosAtaque();

            if (objetivo != null)
            {

                if (distanciaAlJugador < 1.5f) // Si est� a menos de 1 unidad de distancia
                {
                    BasePersonaje personaje = objetivo.GetComponent<BasePersonaje>(); // Suponiendo que el jugador tiene este script
                    if (personaje != null)
                    {
                        personaje.RecibirDaño(dano);
                        objetivo.transform.position += new Vector3(0, 1, 0);
                    }
                }
            }
        }
       
    }


    // Update is called once per frame
    private int nSaltos;
    private Vector2[] posicionesPosibles =
{
    new Vector2(16.5f, -9f),
    new Vector2(23f, -12f),
    new Vector2(30f, -9f),
    new Vector2(23f, -5f)
};
    private void SaltosAtaque()
    {
        cronometroAtaqueSaltos += Time.deltaTime;

        if (cronometroAtaqueSaltos >= 4f && nSaltos == 0)
        {
            transform.position=new Vector3(29.65F,transform.position.y, transform.position.z);
            // Primer salto
            Vector2 direccionSalto = posicionesPosibles[0] - new Vector2(transform.position.x, transform.position.y);
            rb.velocity = new Vector2(-3.7f, rb.velocity.y); // Mantener la velocidad en Y
            rb.AddForce(Vector2.up *10f, ForceMode2D.Impulse); // Agregar impulso hacia arriba
            nSaltos++;
        }
        if (cronometroAtaqueSaltos >= 8f && nSaltos == 1)
        {
            // Primer salto
            Vector2 direccionSalto = posicionesPosibles[0] - new Vector2(transform.position.x, transform.position.y);
            rb.velocity = new Vector2(-4.7f, rb.velocity.y); // Mantener la velocidad en Y
            rb.AddForce(Vector2.up * 4.5f, ForceMode2D.Impulse); // Agregar impulso hacia arriba
            nSaltos++;
        }
        if (cronometroAtaqueSaltos >= 12f && nSaltos == 2)
        {
            // Primer salto
            Vector2 direccionSalto = posicionesPosibles[0] - new Vector2(transform.position.x, transform.position.y);
            rb.velocity = new Vector2(5f, rb.velocity.y); // Mantener la velocidad en Y
            rb.AddForce(Vector2.up * 3.5f, ForceMode2D.Impulse); // Agregar impulso hacia arriba
            nSaltos++;
        }
        if (cronometroAtaqueSaltos >= 16f && nSaltos == 3)
        {
            // Primer salto
            Vector2 direccionSalto = posicionesPosibles[0] - new Vector2(transform.position.x, transform.position.y);
            rb.velocity = new Vector2(4.5f, rb.velocity.y); // Mantener la velocidad en Y
            rb.AddForce(Vector2.up * 8f, ForceMode2D.Impulse); // Agregar impulso hacia arriba
            nSaltos=0;
            cronometroAtaqueSaltos = 0;
        }

    }

    protected override void Morir()
    {
        Instantiate(portalPrefab, transform.position, Quaternion.identity);
        base.Morir();
    }

 



}