using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PortalMagoBoss : MonoBehaviour
{
    public GameObject projectilePrefab; // Prefab del proyectil
    private float cronometro; // Cronómetro para contar el tiempo
    private int cantidadInstancias; // Contador de proyectiles instanciados
    public int maxInstancias = 5; // Número máximo de instancias antes de destruir el objeto

    void Update()
    {
        // Incrementar el cronómetro
        cronometro += Time.deltaTime;

        // Si ha pasado un segundo, instancia un proyectil
        if (cronometro >= 1.5f)
        {
            // Instanciar el proyectil
            Instantiate(projectilePrefab, transform.position, Quaternion.identity);

            // Reiniciar el cronómetro
            cronometro = 0f;

            // Incrementar el contador de instancias
            cantidadInstancias++;

            // Si ya se alcanzó el número máximo de instancias, destruir el objeto
            if (cantidadInstancias >= maxInstancias)
            {
                Destroy(gameObject);
            }
        }
    }
}
