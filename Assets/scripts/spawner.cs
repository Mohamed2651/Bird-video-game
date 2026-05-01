using UnityEngine;

public class Spawner : MonoBehaviour
{
    public Transform jugador;
    public GameObject obstaculoPrefab; // Bombas
    public GameObject paloPrefab;      // Cilindros
    public GameObject monedaPrefab;
    public GameObject powerUpPrefab;

    public float distanciaDelante = 20f;
    public float distanciaEntreSpawns = 7f;
    public float distanciaExtraCilindro = 12f; // He subido un poco el extra para dar más aire

    public float alturaMinima = 16f;
    public float alturaMaxima = 38f;
    public float cambioAltura = 7f;

    private float siguienteSpawnZ;
    private float alturaActual;
    private int ultimoTipo = -1;
    private int repeticiones = 0;

    void Start()
    {
        siguienteSpawnZ = jugador.position.z - distanciaDelante;
        alturaActual = (alturaMinima + alturaMaxima) / 2f;
    }

    void Update()
    {
        while (siguienteSpawnZ > jugador.position.z - distanciaDelante - 50f)
        {
            int tipo = GenerarTipo();
            SpawnObjeto(siguienteSpawnZ, tipo);

            float distanciaAFijar = distanciaEntreSpawns;
            if (tipo == 2)
            {
                distanciaAFijar += distanciaExtraCilindro;
            }

            siguienteSpawnZ -= distanciaAFijar;
        }
    }

    void SpawnObjeto(float zPos, int tipo)
    {
        float cambio = Random.Range(-cambioAltura, cambioAltura);
        alturaActual += cambio;
        alturaActual = Mathf.Clamp(alturaActual, alturaMinima, alturaMaxima);

        Vector3 posicion = new Vector3(jugador.position.x, alturaActual, zPos);

        if (tipo == 0) Instantiate(powerUpPrefab, posicion, Quaternion.identity);
        else if (tipo == 1) Instantiate(obstaculoPrefab, posicion, Quaternion.identity);
        else if (tipo == 2) Instantiate(paloPrefab, posicion, Quaternion.identity);
        else Instantiate(monedaPrefab, posicion, Quaternion.identity);
    }

    int GenerarTipo()
    {
        int random = Random.Range(0, 100);
        int tipo;

        // --- PORCENTAJES EQUILIBRADOS ---
        if (random < 5) tipo = 0;           // 5% PowerUp (Bajo de 8% a 5%)
        else if (random < 15) tipo = 2;      // 10% Cilindros
        else if (random < 48) tipo = 1;      // 33% Bombas
        else tipo = 3;                      // 52% Monedas (El resto)

        // --- REGLAS DE VARIEDAD ESTRICTAS ---

        // 1. Regla del PowerUp: Si el anterior fue PowerUp, este NO puede serlo
        if (tipo == 0 && ultimoTipo == 0)
        {
            tipo = 3; // Lo cambiamos por una moneda
        }

        // 2. Regla del Cilindro: Si el anterior fue Cilindro, este NO puede serlo
        if (tipo == 2 && ultimoTipo == 2)
        {
            tipo = 3; // Lo cambiamos por una moneda
        }

        // 3. Racha de repeticiones generales (Bombas o Monedas)
        if (tipo == ultimoTipo)
        {
            repeticiones++;
            if (repeticiones >= 2)
            {
                // Si llevamos 2 iguales, forzamos cambio
                // Si era bomba (1) ponemos moneda (3), si era moneda ponemos bomba
                tipo = (tipo == 1) ? 3 : 1;
                repeticiones = 0;
            }
        }
        else
        {
            repeticiones = 0;
        }

        ultimoTipo = tipo;
        return tipo;
    }

    public void AjustarSpawnOffset(float delta)
    {
        siguienteSpawnZ += delta;
    }
}