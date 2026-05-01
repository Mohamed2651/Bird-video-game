using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    private Transform jugador;
    public float distanciaDetras = 50f;  // Se borra si el jugador ya lo pasó
    public float distanciaDelante = 100f; // Tu idea: Se borra si está muy lejos adelante

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) jugador = playerObj.transform;
    }

    void Update()
    {
        if (jugador == null) return;

        // Calculamos la diferencia en el eje Z
        // Si el resultado es POSITIVO, el objeto está DETRÁS del jugador.
        // Si el resultado es NEGATIVO, el objeto está DELANTE del jugador.
        float diferenciaZ = transform.position.z - jugador.position.z;

        // 1. Borrar si quedó muy atrás
        if (diferenciaZ > distanciaDetras)
        {
            Destroy(gameObject);
        }
        // 2. Borrar si está muy adelante (Tu idea brillante)
        // Usamos un número negativo porque está por delante en el eje Z descendente
        else if (diferenciaZ < -distanciaDelante)
        {
            Destroy(gameObject);
        }
    }
}