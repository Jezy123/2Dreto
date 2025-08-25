using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Esta clase representa una armadura que aumenta la vida del personaje
public class CristalRubi : Objetos
{
    public int incrementoVida;

    public CristalRubi()
    {
        nombre = "Cristal Rubí";
        descripcion = "Una cristal que aumenta tu salud.";
        incrementoVida = 20; // Por ejemplo, aumenta 20 de vida.
        icono = CargarSpriteDeSpriteSheet("Sprites/Objetos", "Rubi");

    }

    public override void AplicarEfecto(BasePersonaje personaje)
    {
        if (personaje != null)
        {
            personaje.vidaMax += incrementoVida;
            personaje.vidaActual += incrementoVida;
        }
    }
    public override void QuitarEfecto(BasePersonaje personaje)
    {
        if (personaje != null)
        {
            personaje.vidaMax -= incrementoVida;
            personaje.vidaActual -= incrementoVida;
        }
    }
}
