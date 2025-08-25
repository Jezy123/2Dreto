using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoheteDireccion : MonoBehaviour
{
    public float velocidadCohete = 4;          // Velocidad del cohete
    public float tiempoSubida = 0.5f;            // Tiempo durante el cual sube recto inicialmente
    public float rangoDeteccionEnemigos = 15f;   // Rango de búsqueda de enemigos
    public float velocidadGiro = 2f;             // Velocidad con la que gira hacia el enemigo

    private GameObject enemigoCercano;           // Referencia al enemigo más cercano
    private Rigidbody2D rbCohete;               // El Rigidbody2D del cohete
    private float tiempoTranscurrido = 0f;      // Tiempo transcurrido desde el inicio
    private bool subiendo = true;               // Bandera para determinar si está subiendo recto
    private Vector2 direccionActual;
    public GameObject damagePopupPrefab;
    public LayerMask groundLayer;// Dirección actual del cohete
    private Vector2 direccionInicial;
    private GameObject particulasExplosion;

    void Start()
    {
        // Inicializar el Rigidbody2D y buscar el enemigo más cercano
        rbCohete = GetComponent<Rigidbody2D>();
        enemigoCercano = ObtenerEnemigoMasCercano();
        direccionActual = Vector2.up; // Comienza subiendo hacia arriba
        tiempoSubida = 0.5f;
        velocidadCohete = 5;
        velocidadGiro = 6f;

        float variacionAngulo = Random.Range(-15f, 15f); // Variación en grados
        Quaternion rotacionInicial = Quaternion.Euler(0, 0, variacionAngulo);
        direccionInicial = rotacionInicial * Vector2.up; // Aplica la rotación a la dirección hacia arriba

    }

    void Update()
    {
        // Actualizar el tiempo transcurrido
        tiempoTranscurrido += Time.deltaTime;

        if (subiendo)
        {
            // Movimiento recto hacia arriba durante el tiempo de subida
            rbCohete.velocity = direccionInicial.normalized * velocidadCohete;
            if (tiempoTranscurrido >= tiempoSubida)
            {
                subiendo = false;
                enemigoCercano = ObtenerEnemigoMasCercano(); // Actualizar al enemigo más cercano
            }
        }
        else if (enemigoCercano != null)
        {
          
            Vector2 direccionHaciaEnemigo = (enemigoCercano.transform.position - transform.position).normalized;

            // Gradualmente ajustar la dirección actual hacia la dirección del enemigo
            direccionActual = Vector2.Lerp(direccionActual, direccionHaciaEnemigo, velocidadGiro * Time.deltaTime).normalized;
            rbCohete.velocity = direccionActual * velocidadCohete;
        }
        else
        {
       
            rbCohete.velocity = direccionActual * velocidadCohete;
        }

        if (rbCohete.velocity != Vector2.zero)
        {
            float angulo = Mathf.Atan2(rbCohete.velocity.y, rbCohete.velocity.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angulo - 90); // Restar 90 para que el cohete apunte correctamente
        }

        if (tiempoTranscurrido >5 )
        {
            subiendo = false;
            enemigoCercano = ObtenerEnemigoMasCercano(); // Actualizar al enemigo más cercano
        }
    }

    // Buscar al enemigo más cercano dentro del rango de detección
    GameObject ObtenerEnemigoMasCercano()
    {
        GameObject[] enemigos = GameObject.FindGameObjectsWithTag("Enemigo");
        GameObject enemigoCercano = null;
        float distanciaMinima = float.MaxValue;

        foreach (GameObject enemigo in enemigos)
        {
            float distancia = Vector2.Distance(transform.position, enemigo.transform.position);
            if (distancia < distanciaMinima && distancia <= rangoDeteccionEnemigos)
            {
                distanciaMinima = distancia;
                enemigoCercano = enemigo;
            }
        }

        return enemigoCercano;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Enemigo"))
        {
         
            Enemigo enemigo = col.GetComponent<Enemigo>();
            if (enemigo != null)
            {
                enemigo.TakeDamage(25);
                MostrarDamagePopup(25);
            }
             Destroy(gameObject);
            particulasExplosion = Resources.Load<GameObject>("Prefabs/Efectos/ParticulasCohete");
            Instantiate(particulasExplosion, transform.position, Quaternion.identity);



        }
        if (((1 << col.gameObject.layer) & groundLayer) != 0)
        {
            Destroy(gameObject);
            particulasExplosion = Resources.Load<GameObject>("Prefabs/Efectos/ParticulasCohete");
            Instantiate(particulasExplosion, transform.position, Quaternion.identity);

        }

    }

    private void MostrarDamagePopup(int dano)
    {
        GameObject popup = Instantiate(damagePopupPrefab, transform.position, Quaternion.identity);
        popup.GetComponent<DamagePopup>().Configurar(dano,false);
    }

}
