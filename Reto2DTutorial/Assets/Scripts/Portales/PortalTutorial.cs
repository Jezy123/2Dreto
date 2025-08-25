using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalTutorial : MonoBehaviour
{
    public string sceneName = "Menu"; // Nombre de la escena a cargar

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Algo ha tocado el portal: " + other.name); // Verificar qué objeto lo toca

        if (other.CompareTag("Player")) // Verifica si el jugador tocó el portal
        {
            Debug.Log("Jugador detectado, cargando escena...");
            LoadScene();
        }
    }

    void LoadScene()
    {
        Debug.Log("Intentando cargar la escena: " + sceneName);
        SceneManager.LoadScene(sceneName);
    }
}