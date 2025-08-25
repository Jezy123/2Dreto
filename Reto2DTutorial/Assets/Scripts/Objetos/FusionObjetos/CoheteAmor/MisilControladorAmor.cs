using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MisilControladorAmor : MonoBehaviour
{
    public float velocidadCohete = 5;          
    public float tiempoSubida = 0.2f;            
    public float rangoDeteccionEnemigos = 25f;   
    public float velocidadGiro = 3f;             

    private GameObject enemigoCercano;           
    private Rigidbody2D rbCohete;               
    private float tiempoTranscurrido = 0f;     
    private bool subiendo = true;               // Bandera para determinar si está subiendo recto
    private Vector2 direccionActual;
    public GameObject damagePopupPrefab;
    public LayerMask groundLayer;// Dirección actual del cohete
    private Vector2 direccionInicial;
    private GameObject particulasExplosion;
    private Collider2D coliderMisil;
    public int dano;

    void Start()
    {
        // Inicializar el Rigidbody2D y buscar el enemigo más cercano
        rbCohete = GetComponent<Rigidbody2D>();
        coliderMisil = GetComponent<Collider2D>();
        coliderMisil.enabled = false;

        enemigoCercano = ObtenerEnemigoMasCercano();
        direccionActual = Vector2.up; // Comienza subiendo hacia arriba
        tiempoSubida = 0.2f;
        velocidadCohete = 6f;
        velocidadGiro = 4f;
        StartCoroutine(ActivarCollider());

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
        if (enemigoCercano != null)
        {

            Vector2 direccionHaciaEnemigo = (enemigoCercano.transform.position - transform.position).normalized;

            // Gradualmente ajustar la dirección actual hacia la dirección del enemigo
            direccionActual = Vector2.Lerp(direccionActual, direccionHaciaEnemigo, velocidadGiro * Time.deltaTime).normalized;
            rbCohete.velocity = direccionActual * velocidadCohete;
        }
        else
        {
            enemigoCercano = ObtenerEnemigoMasCercano();
            rbCohete.velocity = direccionActual * velocidadCohete;
        }

        if (rbCohete.velocity != Vector2.zero)
        {
            float angulo = Mathf.Atan2(rbCohete.velocity.y, rbCohete.velocity.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angulo - 90); // Restar 90 para que el cohete apunte correctamente
        }

    
    }
    IEnumerator ActivarCollider()
    {
        yield return new WaitForSeconds(0.3f); // Espera 0.2 segundos
        coliderMisil.enabled = true; // Activa el collider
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
                enemigo.TakeDamage(dano);
                MostrarDamagePopup(dano);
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
        popup.GetComponent<DamagePopup>().Configurar(dano, false);
    }

}
