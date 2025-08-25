using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
public class Inventario : MonoBehaviour
{
    public List<Objetos> objetosInventario = new List<Objetos>();
    public BasePersonaje personaje;
    public GameObject canvasInventario;
    private bool inventarioAbierto = false;
    public GameObject slotPrefab; // Prefab del slot
    public Transform gridTransform;
    public GameObject itemPrefab;
    public static Inventario instancia;
    public void Start()
    {
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        canvasInventario.SetActive(false);
        personaje = jugador.GetComponent<BasePersonaje>();
       
    }
    private void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
            DontDestroyOnLoad(canvasInventario);// No destruir entre escenas
        }
        else
        {
            Destroy(gameObject);
            Destroy(canvasInventario);
        }
    }

    public void Update()
    {
        // Abrir o cerrar el inventario al presionar Tab
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            inventarioAbierto = !inventarioAbierto; // Cambiar el estado
            canvasInventario.SetActive(inventarioAbierto);
            Time.timeScale = inventarioAbierto ? 0 : 1;


        }
        if (inventarioAbierto && Input.GetKeyDown(KeyCode.Tab))
        {
            MostrarInventario();
        }
    }

    public void AnadirObjeto(Objetos objeto)
    {
        if (objeto != null)
        {
            objetosInventario.Add(objeto); // Añadir al inventario.
            objeto.AplicarEfecto(personaje); // Aplicar efecto al personaje.
            Debug.Log($"Objeto {objeto.nombre} añadido al inventario.");
        }
        else
        {
            Debug.Log("El objeto es null, no se puede añadir al inventario.");
        }
    }

    public void QuitarObjeto(Objetos objeto)
    {
        if (objeto != null)
        {
            objetosInventario.Add(objeto); // Añadir al inventario.
            objeto.QuitarEfecto(personaje); // Aplicar efecto al personaje.
            Debug.Log($"Objeto {objeto.nombre} añadido al inventario.");
        }
        else
        {
            Debug.Log("El objeto es null, no se puede añadir al inventario.");
        }
    }

    public int ContarItem(string nombreItem)
    {
        int numeroItem=0;
        foreach (var item in objetosInventario)
        {
            if (item.nombre == nombreItem)
            {
                numeroItem++;
            }
        }

        return numeroItem;
    }

    public void MostrarInventario()
    {
        // Limpiar el Grid para evitar duplicados
        foreach (Transform child in gridTransform)
        {
            Destroy(child.gameObject);
        }

        // Instanciar un Slot por cada objeto en el inventario
        foreach (var objeto in objetosInventario)
        {
            // Crear el Slot
            GameObject slot = Instantiate(slotPrefab, gridTransform);
            GameObject item = Instantiate(itemPrefab, slot.transform); // itemPrefab es el prefab del ítem

            // Configurar la imagen del ítem
            DragItem itemImage = item.GetComponent<DragItem>();
            if (itemImage != null)
            {
                itemImage.objetoAsociado = objeto;
                itemImage.SetImage(objeto.icono); // Asignar el sprite del objeto
            }
        }
    }


}
