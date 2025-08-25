using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasePersonaje : MonoBehaviour
{
    public float vidaMax;
    public float vidaActual;
    public int dano;
    public int nsaltos;
    public float velocidad;
    public int oro;
    public int armadura;
    public bool facingRight;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public bool isGrounded = false;
    public float jumpForce;
    public LayerMask groundLayer;
    public LayerMask plataformasLayer;
    public float regeneracionDeVida;
    public float recarga;
    public int contadorDisparos;
    public Inventario inventario;
    public GameObject inventarioObj;
    public int criticoProb;
    public int nsaltosMax;
    public float roboDeVida;
    protected bool tocoCuerda;
    public LayerMask cuerdaLayer; // Capa que representa la cuerda
    public Transform checkCuerda; // Punto de comprobación para detectar la cuerda
    public LayerMask pichosLayer;
    protected bool tocoPichos;
    protected void Flip()
    {
        Vector3 escala = transform.localScale;
        escala.x *= -1;
        transform.localScale = escala;
    }

    private float cronometroInterno = 0f;
    public float velocidadOriginal;
    public int danoOriginal;
    public float recargaOriginal;

    private void Awake()
    {
        Debug.Log("Start() ha sido llamado.");

        // Busca el objeto con la etiqueta "Inventario"
        inventarioObj = GameObject.FindGameObjectWithTag("Inventario");

        // Verifica si el objeto fue encontrado
        if (inventarioObj == null)
        {
            Debug.LogError("No se encontró un objeto con la etiqueta 'Inventario'. Asegúrate de que exista en la escena.");
            return; // Detiene la ejecución si no se encontró el objeto
        }

        // Intenta obtener el componente Inventario
        inventario = inventarioObj.GetComponent<Inventario>();

        // Verifica si el componente Inventario está presente en el objeto
        if (inventario == null)
        {
            Debug.LogError("El objeto con la etiqueta 'Inventario' no tiene el componente Inventario.");
            return; // Detiene la ejecución si no se encontró el componente
        }

        Debug.Log("El componente Inventario fue encontrado correctamente.");
    }
    protected void Regeneracion()
    { 
        cronometroInterno += Time.deltaTime;
        if (cronometroInterno >= 1f)
        {
            if (vidaActual < vidaMax)  
            {
                vidaActual += regeneracionDeVida;
                if (vidaActual > vidaMax)
                {
                    vidaActual = vidaMax;
                }
            }
            
            cronometroInterno = 0f;
        }
    }

    protected int ContarCohete()
    {
        return  inventario.ContarItem("CoheteMisil");
    }

    public int ContarCoheteAmor()
    {
        return inventario.ContarItem("Misil de amor");
    }
    public int ContarRubiAfilado()
    {
        return inventario.ContarItem("Rubi Afilado");
    }



    protected virtual void Morir()
    {
       
        Destroy(gameObject); // Destruir el objeto enemigo
    }

    public virtual void RecibirDaño(int dañoRecibido)
    {
        vidaActual -= dañoRecibido / (1 + (armadura / 100));


        if (vidaActual <= 0)
        {
            Morir();
        }
    }

    public void SumarOro(int cantidad)
    {
        oro += cantidad;
        Debug.Log($"Oro actual: {oro}");
    }

    public bool GastarOro(int cantidad)
    {
        if (oro >= cantidad)
        {
            oro -= cantidad;
            Debug.Log($"Oro restante: {oro}");
            return true;
        }
        else
        {
            Debug.Log("No tienes suficiente oro.");
            return false;
        }
    }
    
    protected bool EnContactoConPared()
    {
        float rayLength = 0.5f;
        Vector2 origin = transform.position;

        // Detectar colisiones en las direcciones izquierda y derecha
        RaycastHit2D hitIzquierda = Physics2D.Raycast(origin, Vector2.left, rayLength, groundLayer);
        RaycastHit2D hitDerecha = Physics2D.Raycast(origin, Vector2.right, rayLength, groundLayer);

        return hitIzquierda.collider != null || hitDerecha.collider != null;
    }

// Determinar la dirección de la pared
    protected int DireccionPared()
    {
        float rayLength = 0.5f;
        Vector2 origin = transform.position;

        RaycastHit2D hitIzquierda = Physics2D.Raycast(origin, Vector2.left, rayLength, groundLayer);
        RaycastHit2D hitDerecha = Physics2D.Raycast(origin, Vector2.right, rayLength, groundLayer);
        if (hitIzquierda.collider != null)
            return -1; // Pared a la izquierda
        if (hitDerecha.collider != null)
            return 1;  // Pared a la derecha
        return 0;      // No hay pared
    }
}
