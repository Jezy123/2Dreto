using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Esta clase representa una armadura que aumenta la vida del personaje
public class Daga : Objetos
{
    public int daga;

    public Daga()
    {
        nombre = "Daga";
        descripcion = "Pequeña, rápida y letal. Ideal para apuñalar enemigos... o cortar pastel en fiestas incómodas.";
        daga = 3;
        icono = CargarSpriteDeSpriteSheet("Sprites/Objetos", "Daga");

    }

    public override void AplicarEfecto(BasePersonaje personaje)
    {

        if (personaje != null)
        {
            personaje.dano += daga;
            personaje.danoOriginal += daga;

        }
    }
    public override void QuitarEfecto(BasePersonaje personaje)
    {

        if (personaje != null)
        {
            personaje.dano -= daga;
            personaje.danoOriginal -= daga;

        }

    }
}
