using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TpInicioMago : MonoBehaviour
{
    public GameObject prefabAInstanciar;   // El prefab que se instanciará
    public GameObject uiElement;           // El objeto de la UI que se activará
    private bool tocado = false;           // Bandera para verificar si ya fue tocado por el jugador

    void Start()
    {
        if (uiElement != null)
        {
            uiElement.SetActive(false);  // Aseguramos que la UI esté desactivada al principio
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        // Verificamos si el objeto tocado es el jugador
        if (col.CompareTag("Player") && !tocado)
        {
            tocado = true; // Marcar como tocado para no ejecutar el código más de una vez

            // Instanciamos el prefab en la posición del objeto que tiene este script
            if (prefabAInstanciar != null)
            {
                Instantiate(prefabAInstanciar, transform.position+new Vector3(0,5,0), Quaternion.identity);
            }

            // Activamos la UI
            if (uiElement != null)
            {
                uiElement.SetActive(true);
            }

            // Desactivamos el collider y el rigidbody
            Collider2D collider = GetComponent<Collider2D>();
            if (collider != null)
            {
                collider.enabled = false; // Desactivamos el collider para que no pueda volver a detectar colisiones
            }

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.isKinematic = true; // Hacemos que el Rigidbody2D deje de ser influenciado por la física
            }
        }
    }
}
