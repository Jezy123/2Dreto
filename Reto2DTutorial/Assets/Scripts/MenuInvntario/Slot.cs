using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class Slot : MonoBehaviour, IDropHandler
{
    Inventario inventario;
    GameObject inventarioObj;

    private void Start()
    {
        inventarioObj = GameObject.FindGameObjectWithTag("Inventario");
        inventario = inventarioObj.GetComponent<Inventario>();
    }
    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;
        DragItem dragItem = dropped.GetComponent<DragItem>();

        GameObject existingItemObject = transform.GetChild(0).gameObject;
        DragItem existingDragItem = existingItemObject.GetComponent<DragItem>();

        if (transform.childCount > 0)
        {
            GameObject existingItem = transform.GetChild(0).gameObject;

            Fusion(existingDragItem, dragItem);
        }

    }

    void Fusion(DragItem existingItem, DragItem newItem)
    {
        BasePersonaje personajeObjetivo = FindObjectOfType<BasePersonaje>();
      

        Objetos objetoExistente = existingItem.objetoAsociado;
        Objetos objetoNuevo = newItem.objetoAsociado;
        if (EsFusionValida(objetoExistente, objetoNuevo))
        {
         
            objetoExistente.QuitarEfecto(personajeObjetivo);
            objetoNuevo.QuitarEfecto(personajeObjetivo);
            RealizarFusion(objetoExistente, objetoNuevo);
            inventario.objetosInventario.Remove(objetoExistente);
            inventario.objetosInventario.Remove(objetoNuevo);
            Destroy(existingItem.gameObject);
            Destroy(newItem.gameObject);
            inventario.MostrarInventario();
        }
    }
    bool EsFusionValida(Objetos objeto1, Objetos objeto2)
    {
        // Combinaciones válidas, sin importar el orden de los objetos
        if ((objeto1.nombre == "Botas" && objeto2.nombre == "Chaleco") ||
            (objeto1.nombre == "Chaleco" && objeto2.nombre == "Botas") ||

            (objeto1.nombre == "Cristal Rubí" && objeto2.nombre == "Daga") ||
            (objeto1.nombre == "Daga" && objeto2.nombre == "Cristal Rubí") ||

            (objeto1.nombre == "Energética" && objeto2.nombre == "Perla De Rejuvenecimiento") ||
            (objeto1.nombre == "Perla De Rejuvenecimiento" && objeto2.nombre == "Energética") ||

            (objeto1.nombre == "CoheteMisil" && objeto2.nombre == "Rompe Corazon") ||
            (objeto1.nombre == "Rompe Corazon" && objeto2.nombre == "CoheteMisil") ||

            (objeto1.nombre == "Anillo del salto" && objeto2.nombre == "Botas") ||
            (objeto1.nombre == "Botas" && objeto2.nombre == "Anillo del salto"))
        {
            return true;
        }

        return false;
    }

    void RealizarFusion(Objetos objetoExistente, Objetos objetoNuevo)
    {
        // Aquí puedes manejar el resultado de la fusión dependiendo de los objetos involucrados
        if ((objetoExistente.nombre == "Botas" && objetoNuevo.nombre == "Chaleco") ||
            (objetoExistente.nombre == "Chaleco" && objetoNuevo.nombre == "Botas"))
        {
            inventario.AnadirObjeto(new BotasBlindadas());
        }
        else if ((objetoExistente.nombre == "Cristal Rubí" && objetoNuevo.nombre == "Daga") ||
                 (objetoExistente.nombre == "Daga" && objetoNuevo.nombre == "Cristal Rubí"))
        {
            inventario.AnadirObjeto(new RubiAfilado());
        }
        else if ((objetoExistente.nombre == "Energética" && objetoNuevo.nombre == "Perla De Rejuvenecimiento") ||
                 (objetoExistente.nombre == "Perla De Rejuvenecimiento" && objetoNuevo.nombre == "Energética"))
        {
            inventario.AnadirObjeto(new EnergeticaPerlada());
        }
        else if ((objetoExistente.nombre == "CoheteMisil" && objetoNuevo.nombre == "Rompe Corazon") ||
                 (objetoExistente.nombre == "Rompe Corazon" && objetoNuevo.nombre == "CoheteMisil"))
        {
            inventario.AnadirObjeto(new MisilDeAmor());
        }
        else if ((objetoExistente.nombre == "Anillo del salto" && objetoNuevo.nombre == "Botas") ||
                 (objetoExistente.nombre == "Botas" && objetoNuevo.nombre == "Anillo del salto"))
        {
            inventario.AnadirObjeto(new BotasTrampolin());
        }
    }
}
