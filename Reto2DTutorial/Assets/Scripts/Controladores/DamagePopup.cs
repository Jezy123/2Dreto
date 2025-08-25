using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;  // Necesario para usar TextMeshPro
public class DamagePopup : MonoBehaviour
{
    public TMP_Text texto;  // Cambiado a TMP_Text
    public float velocidadMovimiento = 2f;
    public float duracion = 1f;
    public float velocidadDesvanecimiento = 2f;

    private Color colorTexto;  // Variable para almacenar el color del texto

    public void Configurar(int cantidadDeDaño,bool critico)
    {
        // Configurar el texto y el color inicial
        texto.text = cantidadDeDaño.ToString();  // Mostrar el daño
        colorTexto = critico ? Color.red : Color.yellow;  // Rojo si es crítico, amarillo si no
        texto.color = colorTexto;  // Asignar el color al texto

    }

    private void Update()
    {
        // Movimiento hacia arriba
        transform.position += Vector3.up * velocidadMovimiento * Time.deltaTime;

        // Desvanecimiento del texto
        colorTexto.a -= velocidadDesvanecimiento * Time.deltaTime;  // Reducir el alfa
        
        if (colorTexto.a <= 0)
        {
            Destroy(gameObject);  // Eliminar el popup cuando se desvanezca
        }
    }
}
