using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnilloSalto : Objetos
{
    public AnilloSalto()
    {
        nombre = "Anillo del salto";
        descripcion = "Un chaleco tan ligero que te hace sentir como si tuvieras resortes en los pies. ¡El único límite es el techo (o tu valentía)!";
        icono = CargarSpriteDeSpriteSheet("Sprites/Objetos", "AnilloSalto");
    }

    public override void AplicarEfecto(BasePersonaje personaje)
    {
        Debug.Log("Aplicado");
        if (personaje != null)
        {
            personaje.nsaltos += 1;
            personaje.nsaltosMax += 1;

        }

    }
    public override void QuitarEfecto(BasePersonaje personaje)
    {
      
        if (personaje != null)
        {
            personaje.nsaltos -= 1;
            personaje.nsaltosMax = 1;

        }

    }
}
