using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.PlayerSettings;
using UnityEngine.Tilemaps;
using System.Linq;

public class ControladorEnemigos : MonoBehaviour
{
    public GameObject slimePrefab; // Prefab del enemigo
    public GameObject MurcielagoPrefab;
    public GameObject VasijaPrefab;
    public Transform jugador; // Referencia al jugador
    public float rangoDeSpawn = 30f; // Rango alrededor del jugador para el spawn
    public float alturaDeSpawn = 1f; // Altura sobre el ground para el spawn
    public float tiempoEntreSpawns = 20f; // Tiempo entre spawns
    public LayerMask groundLayer; // Capa del ground

    public int nivelBaseEnemigos = 1;
    private float cronometroNivel = 0f; // Contador para aumentar el nivel


    public Tilemap tilemap;
    public Tilemap tilemap2;// Referencia al Tilemap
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
        tiempoEntreSpawns = Mathf.Clamp(25f - (nivelBaseEnemigos * 0.5f), 5f, 25f);
        Invoke(nameof(IniciarSpawn), 2f);
        ObtenerMapadeTiles();

        ColocarCofre();
        jugador = GameObject.FindGameObjectWithTag("Player").transform;

        // Recuperar el nivel de los enemigos
        if (PlayerPrefs.HasKey("NivelEnemigos"))
        {
            nivelBaseEnemigos = PlayerPrefs.GetInt("NivelEnemigos");
        }
        
    }

    void IniciarSpawn()
    {
        // Después de 2 segundos, empezamos a invocar el spawn repetido
        InvokeRepeating(nameof(SpawnEnemigo), 0f, tiempoEntreSpawns);
    }

    private void Update()
    {
        // Incrementar el nivel base cada minuto
        cronometroNivel += Time.deltaTime;


        if (cronometroNivel >= 60f) // Cada 60 segundos
        {
            nivelBaseEnemigos++;
            cronometroNivel = 0f;
        }
    }
    private GameObject SeleccionarEnemigo()
    {
        // Sistema de probabilidades dinámicas
        int probabilidad = Random.Range(0, 100);

        if (nivelBaseEnemigos < 5)
        {
            // Niveles bajos: mayoría slimes
            if (probabilidad < 70) return slimePrefab;
            if (probabilidad < 95) return MurcielagoPrefab;
            return VasijaPrefab;
        }
        else if (nivelBaseEnemigos < 10)
        {
            // Niveles intermedios: más murciélagos
            if (probabilidad < 50) return slimePrefab;
            if (probabilidad < 85) return MurcielagoPrefab;
            return VasijaPrefab;
        }
        else
        {
            // Niveles altos: más vasijas
            if (probabilidad < 30) return slimePrefab;
            if (probabilidad < 70) return MurcielagoPrefab;
            return VasijaPrefab;
        }
    }
    private int oleada = 3;
    private void SpawnEnemigo()
    {
        // Filtrar posiciones válidas cercanas al jugador
        List<Vector2> posicionesCercanas = posicionesValidas
            .Where(pos => Vector2.Distance(pos, jugador.position) <= rangoDeSpawn) // Filtrar por rango
            .ToList();

        // Verificar que haya posiciones cercanas disponibles
        if (posicionesCercanas.Count == 0)
        {
            Debug.LogWarning("No hay posiciones válidas cercanas al jugador.");
            return;
        }

        // Generar enemigos
        for (int i = 0; i < oleada + (nivelBaseEnemigos * 0.7); i++)
        {
            // Elegir una posición aleatoria dentro de las posiciones cercanas
            Vector2 posicionDeSpawn = posicionesCercanas[Random.Range(0, posicionesCercanas.Count)];

            // Determinar qué enemigo aparecerá
            GameObject enemigoPrefab = SeleccionarEnemigo();

            // Instanciar el enemigo
            GameObject nuevoEnemigo = Instantiate(enemigoPrefab, posicionDeSpawn + new Vector2(0, alturaDeSpawn), Quaternion.identity);

            // Ajustar el nivel del enemigo
            Enemigo enemigoScript = nuevoEnemigo.GetComponent<Enemigo>();
            if (enemigoScript != null)
            {
                enemigoScript.nivel = nivelBaseEnemigos; // Ajustar nivel del enemigo
            }
        }
    }



    void ColocarCofre()
    {
        for (int x = 0; x < mapa.GetLength(0); x++)
        {
            for (int y = 0; y < mapa.GetLength(1); y++)
            {

                if (mapa[x, y] == 0)
                {

                    if (y > 0 && mapa[x, y - 1] == 1)
                    {
                        posicionesValidas.Add(new Vector2(
                        minPos.x + x, // Convertir el índice `x` del mapa a una posición del mundo
                        minPos.y + y  // Convertir el índice `y` del mapa a una posición del mundo
                        ));
                        int probabilidad = Random.Range(0, 101);

                        if (probabilidad <= 2)
                        {

                            Vector2 posicionCofre = new Vector2(minPos.x + x + 0.5f, minPos.y + y + 0.5f);
                            // Instanciamos el cofre en la posici�n determinada
                            Instantiate(cofrePrefab, posicionCofre, Quaternion.identity);


                        }
                    }
                }
            }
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
                Vector3Int tilePos2 = new Vector3Int(x, y, 0);
                // Si el Tilemap tiene un tile en esta posici�n, asignamos 1, de lo contrario 0
                TileBase tile = tilemap.GetTile(tilePos);
                TileBase tile2 = tilemap2.GetTile(tilePos2);
                if (tile != null)
                {
                    mapa[x - minPos.x, y - minPos.y] = 1; // Hay un tile
                }
                else
                {
                    if (tile2 == null)
                    {
                        mapa[x - minPos.x, y - minPos.y] = 0;
                    }
                    else
                    {
                        mapa[x - minPos.x, y - minPos.y] = 1; //Es el techo de la zona alta
                    }

                }
            }
        }
    }
    private void OnDestroy()
    {
        PlayerPrefs.SetInt("NivelEnemigos", nivelBaseEnemigos);
        PlayerPrefs.Save(); // Guarda los datos
    }

}
