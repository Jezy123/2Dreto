using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RompeCorazones : Objetos
{
    // Start is called before the first frame update
    public RompeCorazones()
    {
        nombre = "Rompe Corazon";
        descripcion = "¿Corazón roto?,¡también las probabilidades! Aumenta tu chance de golpes críticos porque el amor duele... pero los críticos duelen más. ";
        icono = CargarSpriteDeSpriteSheet("Sprites/Objetos", "RompeCorazon");
    }

    // Update is called once per frame
    public override void AplicarEfecto(BasePersonaje personaje)
    {
        Debug.Log("Aplicar Efecto");

        if (personaje != null)
        {
            Debug.Log("Personaje valido");
            personaje.criticoProb += 10;

        }

    }
    public override void QuitarEfecto(BasePersonaje personaje)
    {
        if (personaje != null)
        {
            personaje.criticoProb -= 10;
        }

    }
}
