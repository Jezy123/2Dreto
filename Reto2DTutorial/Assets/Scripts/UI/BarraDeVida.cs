using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class BarraDeVida : MonoBehaviour
{
    public Image barra;
    public BasePersonaje personaje;
    private 
    void Start()
    {
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        personaje = jugador.GetComponent<BasePersonaje>();
    }

    // Update is called once per frame
    void Update()
    {
        barra.fillAmount= personaje.vidaActual/personaje.vidaMax;
    }
}
