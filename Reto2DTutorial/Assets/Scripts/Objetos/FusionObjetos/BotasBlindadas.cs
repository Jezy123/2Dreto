using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BotasBlindadas : Objetos
{

    public BotasBlindadas()
    {
        nombre = "Botas Blindadas";
        descripcion = "Porque no hay mejor defensa que correr rápido y no estar ahí para recibir el golpe. ¡Protección y huida garantizadas!";
        icono = CargarSpriteDeSpriteSheet("Sprites/Objetos", "BotasBlindadas");

    }

    public override void AplicarEfecto(BasePersonaje personaje)
    {
       
    }
    public override void QuitarEfecto(BasePersonaje personaje)
    {
      
    }
}
