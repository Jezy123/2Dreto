using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI; 

public class DragItem : MonoBehaviour, IBeginDragHandler,IDragHandler,IEndDragHandler
{
    // Start is called before the first frame update
    public Image image;
    public Objetos objetoAsociado;

    [HideInInspector]public Transform parentAfterDrag;
    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("Empieza");
        parentAfterDrag = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        image.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("Arrasreo");
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        transform.SetParent(parentAfterDrag);
        image.raycastTarget = true;
    }
    public void SetImage(Sprite sprite)
    {
        if (image != null)
        {
            image.sprite = sprite; // Asignar el sprite a la imagen
        }
    }
}
