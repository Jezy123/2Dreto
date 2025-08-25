using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class VidaNyxaron : MonoBehaviour
{
    public Image barraDeVida; // Referencia al componente Image en la interfaz
    private MagoBoss magoBoss;  // Referencia al jefe

    void Start()
    {
        // Buscar automáticamente el objeto con el script MagoBoss en la escena
        magoBoss = FindObjectOfType<MagoBoss>();

        // Asegurarnos de que se encontró el objeto
        if (magoBoss != null && barraDeVida != null)
        {
            // Configurar la barra de vida
            barraDeVida.fillAmount = magoBoss.vida / magoBoss.vidaMax;
        }
        else
        {
            Debug.LogError("MagoBoss no encontrado o barra de vida no asignada.");
        }
    }

    void Update()
    {
        if (magoBoss == null)
        {
            magoBoss = FindObjectOfType<MagoBoss>();
        }
        // Sincronizamos el valor de la barra con la vida del jefe
        if (magoBoss != null && barraDeVida != null)
        {
            // Actualizamos el valor de fillAmount en función de la vida actual
            barraDeVida.fillAmount = magoBoss.vida / magoBoss.vidaMax;

            // Opcional: Ocultar barra si el jefe muere
            if (magoBoss.vida <= 0)
            {
                barraDeVida.gameObject.SetActive(false);
            }
        }
    }
}
