using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Puerta : MonoBehaviour, IInteractuable
{
    private BasePersonaje personajeObjetivo;
    public GameObject Tp;
    
    void Start()
    {
        personajeObjetivo = FindObjectOfType<BasePersonaje>();

    }
    public void Interactuar()
    {
        personajeObjetivo.transform.position = Tp.transform.position- new Vector3(0,0,1);
        Debug.Log("Interactuar");

    }
    public string ObtenerMensajeInteraccion()
    {
        return "Presiona 'Shift' para abrir el cofre.";
    }
}
