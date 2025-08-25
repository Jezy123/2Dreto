using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

[System.Serializable]
public class Objetos 
{
    public string nombre;  // Nombre del objeto
    public Sprite icono;   // Icono del objeto (para la UI)
    public string descripcion; // Descripción del objeto


    protected Sprite CargarSpriteDeSpriteSheet(string spriteSheetPath, string spriteName)
    {
        Sprite[] sprites = Resources.LoadAll<Sprite>(spriteSheetPath); // Carga todos los sprites del sprite sheet
       
        foreach (Sprite sprite in sprites)
        {
            if (sprite.name == spriteName) // Busca el sprite por su nombre
            {
                return sprite;
            }
        }
        return null;
    }

    public virtual void AplicarEfecto(BasePersonaje personaje)
    {
        
    }
    public virtual void QuitarEfecto(BasePersonaje personaje)
    {

    }
}
