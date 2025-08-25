using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cohete : Objetos   
{
    public Cohete()
    {
        nombre = "CoheteMisil";
        descripcion = "CoheteMisil dos por uno";
        icono = CargarSpriteDeSpriteSheet("Sprites/Objetos", "CoheteMisil");

    }

    public override void AplicarEfecto(BasePersonaje personaje)
    {
    }
}
