using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Esta clase representa una armadura que aumenta la vida del personaje
public class Botas : Objetos
{
    public float velocidad;

    public Botas()
    {
        nombre = "Botas";
        descripcion = "Mas velocidad";
        velocidad = 0.2f;
        icono = CargarSpriteDeSpriteSheet("Sprites/Objetos", "Botas");

    }

    public override void AplicarEfecto(BasePersonaje personaje)
    {

        if (personaje != null)
        {
            personaje.velocidad += velocidad;
            personaje.velocidadOriginal += velocidad;

        }

    }
    public override void QuitarEfecto(BasePersonaje personaje)
    {

        if (personaje != null)
        {
            personaje.velocidad -= velocidad;
            personaje.velocidadOriginal -= velocidad;

        }

    }
}
