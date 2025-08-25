using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;        // El objeto (personaje) que la cámara debe seguir
    public Vector3 offset;          // Desplazamiento desde la posición del objetivo
    public float smoothSpeed = 0.125f; // Velocidad de suavizado

    private void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
    }
    void LateUpdate()
    {
        
        if (target != null)
        {
            Vector3 desiredPosition = target.position + offset;

            // Mantener los valores instantáneos para X y Z, pero suavizar Y
            Vector3 smoothedPosition = new Vector3(
                desiredPosition.x,                               // X: sigue instantáneamente
                Mathf.Lerp(transform.position.y, desiredPosition.y, smoothSpeed), // Y: suavizado
                desiredPosition.z                                // Z: sigue instantáneamente
            );

            // Actualizar posición de la cámara
            transform.position = smoothedPosition;
        }
        
    }
}
