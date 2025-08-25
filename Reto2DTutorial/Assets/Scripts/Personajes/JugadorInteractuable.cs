using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;


public class JugadorInteractuar : MonoBehaviour
{
    public KeyCode teclaInteraccion = KeyCode.LeftShift; // Tecla para interactuar
    private IInteractuable objetoInteractuableActual; // Objeto interactuable actual con el que el jugador puede interactuar
  
    private void Update()
    {
        // Detectar cuando se presiona la tecla de interacción
        if (Input.GetKeyDown(teclaInteraccion) && objetoInteractuableActual != null)
        {
            // Interactuar con el objeto actual
            objetoInteractuableActual.Interactuar();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Detectar si el objeto que entra en el área es interactuable
        IInteractuable interactuable = collision.GetComponent<IInteractuable>();
        if (interactuable != null)
        {
            objetoInteractuableActual = interactuable; // Almacenar el objeto interactuable
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        IInteractuable interactuable = collision.GetComponent<IInteractuable>();
        if (interactuable != null && interactuable == objetoInteractuableActual)
        {
            objetoInteractuableActual = null; // Limpiar el objeto interactuable actual
        }
    }
}