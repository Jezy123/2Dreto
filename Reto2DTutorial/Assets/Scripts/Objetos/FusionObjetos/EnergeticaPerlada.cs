using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnergeticaPerlada : Objetos
{
    // Start is called before the first frame update
    public EnergeticaPerlada()
    {
        nombre = "Rubi Afilado";
        descripcion = "Te da alas y un poco más. Te sentirás fresco como una lechuga mientras saltas por los aires";
        icono = CargarSpriteDeSpriteSheet("Sprites/Objetos", "EnergeticaPerlada");

    }

    public override void AplicarEfecto(BasePersonaje personaje)
    {

    }
    public override void QuitarEfecto(BasePersonaje personaje)
    {

    }
}
