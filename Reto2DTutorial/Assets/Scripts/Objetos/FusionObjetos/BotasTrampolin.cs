using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BotasTrampolin : Objetos
{
    // Start is called before the first frame update
    public BotasTrampolin()
    {
        nombre = "Botas Trampolin";
        descripcion = "Salta como si llevaras un trampolín en cada pie. Altura extrema garantizada, aterrizajes no tanto.";
        icono = CargarSpriteDeSpriteSheet("Sprites/Objetos", "BotasTrampolin");

    }

    public override void AplicarEfecto(BasePersonaje personaje)
    {
        personaje.jumpForce += 3f ;
    }
    public override void QuitarEfecto(BasePersonaje personaje)
    {

    }
}
