using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RubiAfilado : Objetos
{
    public RubiAfilado()
    {
        nombre = "Rubi Afilado";
        descripcion = "Un arma que brilla mientras apuñalas. Tus enemigos quedarán deslumbrados... justo antes de caer.";
        icono = CargarSpriteDeSpriteSheet("Sprites/Objetos", "RubiAfilado");

    }

    public override void AplicarEfecto(BasePersonaje personaje)
    {

    }
    public override void QuitarEfecto(BasePersonaje personaje)
    {

    }
}
