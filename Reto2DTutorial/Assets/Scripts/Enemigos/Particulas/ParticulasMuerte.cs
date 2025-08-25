using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticulasMuerte : MonoBehaviour
{
    public float tiempoDeVida = 1f;

    // Start is called before the first frame update
    void Start()
    {
        // Destruir este objeto después de que pase tiempoDeVida
        Destroy(gameObject, tiempoDeVida);
    }
}