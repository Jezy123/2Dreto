using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Esta clase representa una armadura que aumenta la vida del personaje
public class Chaleco : Objetos
{
    public int armadura;

    public Chaleco()
    {
        nombre = "Chaleco";
        descripcion = "Podria ser Inca pero resuleto ser maya";
        armadura = 4;
        icono = CargarSpriteDeSpriteSheet("Sprites/Objetos", "Chaleco");
    }

    public override void AplicarEfecto(BasePersonaje personaje)
    {
        if (personaje != null)
        {
            personaje.armadura += armadura;
        }
    }
    public override void QuitarEfecto(BasePersonaje personaje)
    {
        if (personaje != null)
        {
            personaje.armadura -= armadura;
        }
    }
}
