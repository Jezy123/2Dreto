using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;  // Necesario para usar TextMesh Pro
using UnityEngine.UI;
using System.Collections;
public class Cooldown : MonoBehaviour
{
    // Referencia al personaje
    public BasePersonaje personaje;

    // Referencias a los textos de cooldown en la UI
    public TextMeshProUGUI[] textosCooldown;
    public TextMeshProUGUI oro;
    void Start()
    {
        // Encontrar al jugador por su etiqueta "Player" y obtener el componente BasePersonaje
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        personaje = jugador.GetComponent<BasePersonaje>();
    }

    void Update()
    {
        // Actualizar los textos de los cooldowns
        oro.text = personaje.oro.ToString();
        // Habilidad E
        if (personaje is Pistolero pistolero)
        {
            if (1 - pistolero.cronometro <0)
            {
                textosCooldown[0].text = "Click";
            }
            else
            {
                textosCooldown[0].text = (pistolero.recarga-pistolero.cronometro).ToString("F1");
            }
            if (pistolero.TiempoRestanteHabilidadQ() == 0) {

                textosCooldown[1].text = "Q";
            } else
            {
                textosCooldown[1].text = pistolero.TiempoRestanteHabilidadQ().ToString("F1");
            }

            if (pistolero.TiempoRestanteHabilidadE() == 0)
            {

                textosCooldown[2].text = "E";
            }
            else
            {
                textosCooldown[2].text = pistolero.TiempoRestanteHabilidadE().ToString("F1");
            }
            if (pistolero.TiempoRestanteHabilidadR() == 0)
            {

                textosCooldown[3].text = "R";
            }
            else
            {
                textosCooldown[3].text = pistolero.TiempoRestanteHabilidadR().ToString("F1");
            }


        }
    }
}