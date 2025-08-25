using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Esta clase representa una armadura que aumenta la vida del personaje
public class PerlaRejuvenecimiento : Objetos
{
    public float regeneracion;

    public PerlaRejuvenecimiento()
    {
        nombre = "Perla De Rejuvenecimiento";
        descripcion = "Una perla mágica que te cuida como una abuela: te da cariño y te ayuda a sanar, pero no esperes galletas.";
        regeneracion = 0.1f;
        icono = CargarSpriteDeSpriteSheet("Sprites/Objetos", "PerlaRejuvenecimiento");

    }

    public override void AplicarEfecto(BasePersonaje personaje)
    {
        if (personaje != null)
        {
            personaje.regeneracionDeVida += regeneracion;

        }
    }
    public override void QuitarEfecto(BasePersonaje personaje)
    {
        if (personaje != null)
        {
            personaje.regeneracionDeVida -= regeneracion;

        }
    }
}
