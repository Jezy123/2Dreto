using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileChecker : MonoBehaviour
{
    public Tilemap tilemap; // Referencia al Tilemap
    private int[,] mapa;
    private List<Vector2> posicionesValidas = new List<Vector2>(); // Lista de posiciones válidas

    public Vector3Int minPos; // Posici�n m�nima en el Tilemap (esquina inferior izquierda)
    public Vector3Int maxPos;
    public GameObject cofrePrefab;// Posici�n m�xima en el Tilemap (esquina superior derecha)

    void Start()
    {
        // Inicializamos el array con el tama�o adecuado
        int width = maxPos.x - minPos.x + 1;
        int height = maxPos.y - minPos.y + 1;
        mapa = new int[width, height];

        ObtenerMapadeTiles();
        ImprimirMapa();
        ColocarCofre();
        foreach( Vector2 posicion in posicionesValidas)
        {
            Debug.Log(posicion);
        }
    }

    void ObtenerMapadeTiles()
    {
        // Recorremos el �rea del Tilemap
        for (int x = minPos.x; x <= maxPos.x; x++)
        {
            for (int y = minPos.y; y <= maxPos.y; y++)
            {
                Vector3Int tilePos = new Vector3Int(x, y, 0);

                // Si el Tilemap tiene un tile en esta posici�n, asignamos 1, de lo contrario 0
                TileBase tile = tilemap.GetTile(tilePos);
                if (tile != null)
                {
                    mapa[x - minPos.x, y - minPos.y] = 1; // Hay un tile
                }
                else
                {
                    mapa[x - minPos.x, y - minPos.y] = 0; // No hay tile
                }
            }
        }
    }

    void ImprimirMapa()
    {
        // Crear un string para almacenar la visualizaci�n del mapa
        string mapaString = "Mapa de Tiles:\n";
        string lineaSeparator = "-----------------------------\n"; // L�nea de separaci�n

        // A�adir l�nea de separaci�n
        mapaString += lineaSeparator;

        // Recorremos el array bidimensional de abajo hacia arriba
        for (int y = mapa.GetLength(1) - 1; y >= 0; y--) // Invertir el orden de las filas
        {
            for (int x = 0; x < mapa.GetLength(0); x++)
            {
                // Establecer el color para los "1" (tile presente) y "0" (tile vac�o)
                if (mapa[x, y] == 1)
                {
                    mapaString += "1"; // Representaci�n para tiles
                }
                else
                {
                    mapaString += "0"; // Representaci�n para espacios vac�os
                }
            }
            mapaString += "\n";
        }

        // A�adir la l�nea de separaci�n final
        mapaString += lineaSeparator;

        // Imprimir el mapa en la consola
        Debug.Log(mapaString);
    }
    void ColocarCofre()
    {
        for (int x = 0; x < mapa.GetLength(0); x++)
        {
            for (int y = 0; y < mapa.GetLength(1); y++)
            {
              
                if (mapa[x, y] == 0)
                {
                     posicionesValidas.Add(new Vector2(
                         minPos.x + x + 0.5f, // Convertir el índice `x` del mapa a una posición del mundo
                         minPos.y + y + 0.5f  // Convertir el índice `y` del mapa a una posición del mundo
                     ));


                    if (y > 0 && mapa[x, y - 1] == 1)
                    {
                        
                        int probabilidad = Random.Range(0, 101); 

                        if (probabilidad <= 5)
                        {
                         
                            Vector2 posicionCofre = new Vector2(minPos.x + x+0.5f, minPos.y + y+0.5f);
                            // Instanciamos el cofre en la posici�n determinada
                            Instantiate(cofrePrefab, posicionCofre, Quaternion.identity);

                            Debug.Log($"Cofre colocado en {posicionCofre}");
                        }
                    }
                }
            }
        }
    }


}
