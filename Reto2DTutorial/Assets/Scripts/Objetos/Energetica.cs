using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Esta clase representa una armadura que aumenta la vida del personaje
public class Energetica : Objetos
{
    public float tiempo;

    public Energetica()
    {
        nombre = "Energética";
        descripcion = "Perfecta para convertirte en un monster";
        tiempo = 0.9f;
        icono = CargarSpriteDeSpriteSheet("Sprites/Objetos", "Energetica");

    }

    public override void AplicarEfecto(BasePersonaje personaje)
    {
        if (personaje != null)
        {
            personaje.recarga *= tiempo;
            personaje.recargaOriginal*= tiempo;

        }
    }
    public override void QuitarEfecto(BasePersonaje personaje)
    {
        if (personaje != null)
        {
            personaje.recarga /= tiempo;
            personaje.recargaOriginal /= tiempo;

        }
    }

}
