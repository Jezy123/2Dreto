using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class Cofre : MonoBehaviour, IInteractuable
{
    [System.Serializable]
    public class Recompensa
    {
        public Objetos objeto; // Objeto que representa la recompensa
    }

    public GameObject menuRecompensas; // Referencia al men� de recompensas
    public List<Recompensa> recompensas ;
    public List<Recompensa> recompensasDelCofre;
    public Button[] botonesRecompensas; // Botones del men� para las recompensas
    public Inventario inventario;
    public int precio;// Referencia al inventario del jugador

    private bool abierto = false;
    private BasePersonaje personajeObjetivo;
    private SpriteRenderer spriteRenderer;
    public Sprite nuevoSprite;


    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        recompensas = new List<Recompensa>()
        {
            new Recompensa { objeto = new Botas() },
            new Recompensa { objeto = new Chaleco() },
            new Recompensa { objeto = new CristalRubi() },
            new Recompensa { objeto = new Daga() },
            new Recompensa { objeto = new Energetica() },
            new Recompensa { objeto = new PerlaRejuvenecimiento() },
            new Recompensa { objeto = new Cohete() },
            new Recompensa { objeto = new RompeCorazones() },
            new Recompensa { objeto = new AnilloSalto() },
        };
        
        for (int i = 0; i < 3; i++)
        {
            int indexAleatorio = Random.Range(0, recompensas.Count);// Obtener un �ndice aleatorio

            recompensasDelCofre.Add(recompensas[indexAleatorio]);
          

        }
        precio = 100;
        personajeObjetivo = FindObjectOfType<BasePersonaje>();
        inventario = FindObjectOfType<Inventario>();
  

    }

    public void Interactuar()
    {
        if (precio <= personajeObjetivo.oro)
        {
            if (!abierto)
            {
                abierto = true;
                Time.timeScale = 0; // Pausar el juego
                menuRecompensas.SetActive(true); // Mostrar el men�
                personajeObjetivo.GastarOro(precio);
                ConfigurarBotones();
            }
           
        }
        
   
    }

    private void ConfigurarBotones()
    {
        for (int i = 0; i < botonesRecompensas.Length; i++)
        {
            if (i < recompensasDelCofre.Count)
            {
           
                Image imagenHija = botonesRecompensas[i].transform.Find("Image").GetComponent<UnityEngine.UI.Image>();
                imagenHija.sprite = recompensasDelCofre[i].objeto.icono;

                TextMeshProUGUI textoHijo = botonesRecompensas[i].GetComponentInChildren<TextMeshProUGUI>();
                textoHijo.text = recompensasDelCofre[i].objeto.descripcion;

                    int index = i;
                botonesRecompensas[i].onClick.AddListener(() => SeleccionarRecompensa(index));
                botonesRecompensas[i].gameObject.SetActive(true); // Hacer el bot�n visible
                Debug.Log("Listener agregado para el botón: " + index);
            }
            
        }
    }


    public void SeleccionarRecompensa(int index)
    {
        Debug.Log("click en boton "+index );
        Recompensa recompensaSeleccionada = recompensasDelCofre[index];
        Debug.Log(recompensaSeleccionada);
        // A�adir el objeto al inventario
        if (recompensaSeleccionada.objeto != null)
        {
            Debug.Log($"Recompensa seleccionada: {recompensaSeleccionada.objeto.nombre}");
            inventario.AnadirObjeto(recompensaSeleccionada.objeto);
        }
        else
        {
            Debug.LogError("No se ha encontrado un objeto v�lido en la recompensa.");
        }

        CerrarMenu();

    }

    private void CerrarMenu()
    {
    
        Time.timeScale = 1;
        menuRecompensas.SetActive(false);
        spriteRenderer.sprite = nuevoSprite;
    }

    public string ObtenerMensajeInteraccion()
    {
        return "Presiona 'Shift' para abrir el cofre.";
    }
}
