using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class CargaNivelVerde : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(TeletransportarJugador()); // Inicia la corrutina con la espera
    }

    IEnumerator TeletransportarJugador()
    {
        yield return new WaitForSeconds(0.1f); // Espera 0.1 segundos antes de continuar

        GameObject jugador = GameObject.FindWithTag("Player");
        if (jugador != null)
        {
            jugador.transform.position = transform.position; // Teletransporta al jugador a la posición del objeto
            Debug.Log("Jugador teletransportado a: " + transform.position);
        }
        else
        {
            Debug.LogWarning("No se encontró el jugador.");
        }
    }
}
