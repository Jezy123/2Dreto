using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MisilDeAmor : Objetos
{
    // Start is called before the first frame update
    public MisilDeAmor()
    {
        nombre = "Misil de amor";
        descripcion = "Un proyectil directo al corazón. Literalmente. Más romántico que cualquier cita, pero también más explosivo.";
        icono = CargarSpriteDeSpriteSheet("Sprites/Objetos", "MisilDeAmor");

    }

    public override void AplicarEfecto(BasePersonaje personaje)
    {

    }
    public override void QuitarEfecto(BasePersonaje personaje)
    {

    }
}
