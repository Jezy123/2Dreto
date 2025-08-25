using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MenuManager : MonoBehaviour
{
    // Referencias a los botones
    public GameObject mainMenu;
    public GameObject characterSelectionMenu;
    private int personajeGuardado;
    // Función para iniciar el juego (Mostrar el menú de selección de personajes)ç

    private void Start()
    {
        PlayerPrefs.SetInt("NivelEnemigos", 1);
  
        
        foreach (GameObject obj in FindObjectsOfType<GameObject>())
        {
            if (obj.scene.buildIndex == -1) // Esto indica que el objeto está en DontDestroyOnLoad
            {
                Destroy(obj);
            }
        }
     


    }
    void DestroyInventario()
    {
        GameObject inventario = GameObject.Find("InventarioUI");

        if (inventario != null)
        {
            // Habilitar temporalmente el objeto
            inventario.SetActive(true);

            // Destruir el objeto después de un corto tiempo
            Destroy(inventario);
        }
        else
        {
            Debug.Log("No se encontró el inventario");
        }
    }

    public void StartGame()
    {
        mainMenu.SetActive(true); // Ocultar el menú principal
        characterSelectionMenu.SetActive(false); // Mostrar el menú de selección de personajes
    }

    // Función para ir al tutorial
    public void ShowTutorial()
    {
        // Aquí puedes cargar un tutorial o mostrar un mensaje
        Debug.Log("Mostrar Tutorial");
        SceneManager.LoadScene("TutorialDefinitivo");
    }
    public void EleguirPersonaje()
    {
        // Aquí puedes cargar un tutorial o mostrar un mensaje
        mainMenu.SetActive(false); // Ocultar el menú principal
        characterSelectionMenu.SetActive(true);
    }

    public void SelectCharacter(int characterID)
    {
        Debug.Log("Personaje seleccionado: " + characterID);
        personajeGuardado = characterID;
        // Aquí puedes agregar lógica para usar el personaje seleccionado
    }
    public void Listo()
    {
        personajeGuardado = 1;
        PlayerPrefs.SetInt("PersonajeSeleccionado", personajeGuardado);
        PlayerPrefs.Save();  // Asegúrate de guardar los cambios
        SceneManager.LoadScene("Mazmorra");
    }
    // Función para salir del juego
    public void QuitGame()
    {
        Application.Quit(); // Salir de la aplicación
        Debug.Log("Salir del juego");
    }
}
