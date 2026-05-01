using UnityEngine;

public class followPlayer : MonoBehaviour
{
    public Transform jugador;
    private Vector3 offset;

    void Start()
    {
        // Guarda la distancia inicial entre cámara y jugador
        offset = transform.position - jugador.position;
    }

    void LateUpdate()
    {
        // Mantiene siempre esa distancia
        transform.position = jugador.position + offset;
    }
}