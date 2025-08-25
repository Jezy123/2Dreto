using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BalaPrefab : MonoBehaviour
{
    public float maxDistance = 15f; 
    private Vector2 startPosition;
    public LayerMask groundLayer;
    public string enemyTag = "Enemigo";
    public static int dano;
    public GameObject damagePopupPrefab;
    public static int penetracion = 1;
    public static bool critico;
  
    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        // Guardar la posición inicial
        startPosition = transform.position;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        maxDistance = 15f;

    }

    void Update()
    {
      
        float distanciaRecorrida = Vector2.Distance(startPosition, transform.position);

        if (distanciaRecorrida >= maxDistance)
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Enemigo"))
        {
            penetracion -= 1;
            Enemigo enemigo = col.GetComponent<Enemigo>();
            if (enemigo != null)
            {
                enemigo.TakeDamage(dano);
                MostrarDamagePopup(dano, critico); 
            }

            if (penetracion <=0)
            {
                Destroy(gameObject);

            }

       
        }
        if (((1 << col.gameObject.layer) & groundLayer) != 0)
        {
            Destroy(gameObject); 
        }
     
    }

    private void MostrarDamagePopup(int dano,bool critico)
    {
        GameObject popup = Instantiate(damagePopupPrefab, transform.position, Quaternion.identity);
        popup.GetComponent<DamagePopup>().Configurar(dano,critico);
    }
}


