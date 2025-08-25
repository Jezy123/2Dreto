using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class ControladorJuego : MonoBehaviour
{
    public Inventario inventario;
    public static ControladorJuego instancia;// Referencia al inventario.
    public GameObject[] personajesPrefabs;  // Un array de prefabs de personajes
    private GameObject personajeInstanciado;
    private void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);  // No destruir entre escenas
        }
        else
        {
            Destroy(gameObject);  // Si ya existe, destruir la nueva instancia
            return;
        }

        if (inventario == null)
        {
            Debug.LogError("El inventario no está asignado en el ControladorJuego.");
        }
        CargarPersonajeSeleccionado();
    }

    public Transform spawnPoint;  // El punto de spawn donde aparecerá el personaje



    void CargarPersonajeSeleccionado()
    {
        // Leer la selección del personaje desde PlayerPrefs
        int idPersonaje = PlayerPrefs.GetInt("PersonajeSeleccionado", 0);  // 0 es el valor por defecto si no hay selección guardada

        if (idPersonaje >= 0 && idPersonaje < personajesPrefabs.Length)
        {
            // Instanciar el personaje en el punto de spawn

            personajeInstanciado =Instantiate(personajesPrefabs[0], spawnPoint.transform.position, Quaternion.identity);
            DontDestroyOnLoad(personajeInstanciado);
        }
        else
        {
            Debug.LogError("ID del personaje no válido");
        }
    }
}
