using UnityEngine;

public class RecicladorSuelo : MonoBehaviour
{
    public Transform jugador;
    public float limiteZ = 250f;
    public float puntoRetornoZ = 850f;

    private TeleportFlash flash;
    private Rigidbody rbJugador;
    private static readonly string[] tagsAMover = { "Obstacle", "Moneda", "PowerUp" };

    void Start()
    {
        flash = gameObject.AddComponent<TeleportFlash>();
        if (jugador != null)
            rbJugador = jugador.GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (jugador == null) return;

        if (jugador.position.z <= limiteZ)
            DesplazarMundo();
    }

    void DesplazarMundo()
    {
        float delta = puntoRetornoZ - jugador.position.z;
        Vector3 desplazamiento = new Vector3(0f, 0f, delta);

        // Mover jugador y sincronizar Rigidbody para evitar glitch de física
        jugador.position += desplazamiento;
        if (rbJugador != null)
            rbJugador.position = jugador.position;

        foreach (string tag in tagsAMover)
        {
            foreach (GameObject obj in GameObject.FindGameObjectsWithTag(tag))
                obj.transform.position += desplazamiento;
        }

        Spawner spawner = Object.FindFirstObjectByType<Spawner>();
        if (spawner != null)
            spawner.AjustarSpawnOffset(delta);

        flash.Disparar();
    }
}