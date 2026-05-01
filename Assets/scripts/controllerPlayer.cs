using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class controllerPlayer : MonoBehaviour
{
    [Header("Ajustes de Movimiento")]
    public float velocidad = 10f;
    public float fuerzaSalto = 15f;
    public float multiplicadorGravedad = 20f;

    private float velocidadOriginal;
    private float saltoOriginal;
    private float gravedadOriginal;
    private Rigidbody rb;

    [Header("UI y Puntuación")]
    public int vida = 3;
    private int puntos = 0;
    public TextMeshProUGUI textoVida;
    public TextMeshProUGUI textoGameOver;
    public Button buttonReiniciar;
    public TextMeshProUGUI textoPuntos;
    public TextMeshProUGUI textoNoVolar;
    public TextMeshProUGUI textoTiempoRestante;

    [Header("Puntuaciones Guardadas")]
    public TextMeshProUGUI textoPuntuacionFinal;
    public TextMeshProUGUI textoMejorPuntuacion;
    public TextMeshProUGUI textoNuevoRecord;
    public TextMeshProUGUI textoMejorEnMenu;
    public GameObject gameOverMenu;
    public GameObject uiJuego;

    public TMP_InputField inputNombre;
    public TextMeshProUGUI textoNombre;

    [Header("Efectos y Sonidos")]
    public AudioClip sonidoMoneda;
    public AudioClip sonidoExplosion;
    public AudioClip sonidoPowerUp;
    public GameObject objetoMenu;
    public GameObject prefabExplosion;
    public GameObject prefabEfectoPowerUp;
    private TrailRenderer estelaVelocidad;

    private bool dificultadAplicada = false;
    private bool tienePowerUp = false;
    private AudioSource miAudio;
    public TextMeshProUGUI mensajeMotivador;
    private int ultimoHitoAlcanzado = 0;

    private float tiempoFuera=5f;

    private bool noEstaVolando=false;


    void Start()
    {
        // 1. Congelamos el tiempo totalmente al iniciar
        Time.timeScale = 0f;
        miAudio = GetComponent<AudioSource>();

        // 2. Activamos el menú
        if (objetoMenu != null)
            objetoMenu.SetActive(true);

        rb = GetComponent<Rigidbody>();

        velocidadOriginal = velocidad;
        saltoOriginal = fuerzaSalto;
        gravedadOriginal = multiplicadorGravedad;

        if (textoPuntos != null)
            textoPuntos.text = "Puntos: 0";

        if (textoGameOver != null)
            textoGameOver.gameObject.SetActive(false);

        if (textoNuevoRecord != null)
            textoNuevoRecord.gameObject.SetActive(false);

        if (textoMejorEnMenu != null)
            textoMejorEnMenu.text = "Récord: " + ScoreManager.MejorPuntuacion;

        estelaVelocidad = GetComponent<TrailRenderer>();

        ActualizarVida();

        if (inputNombre != null)
            inputNombre.text = PlayerPrefs.GetString("NombreJugador", "");
    }

    void FixedUpdate()
    {
        if (Time.timeScale > 0f)
        {
            rb.AddForce(Vector3.down * multiplicadorGravedad, ForceMode.Acceleration);

            Vector3 velocidadZ = transform.forward * velocidad;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y, velocidadZ.z);
        }
    }

    void Update()
    {
        if (transform.localScale.x != 5f)
        {
            transform.localScale = new Vector3(5f, 5f, 5f);
        }

        if (Time.timeScale > 0f && !dificultadAplicada)
        {
            AplicarDificultad();
            dificultadAplicada = true;
        }

        if (Time.timeScale > 0f)
        {
            if ((Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) && transform.position.y < 43f)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
                rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
            }
        }

        if (transform.position.y < 10f)
        {
            if (!noEstaVolando)
            {
                noEstaVolando = true;
                if (textoNoVolar != null) textoNoVolar.gameObject.SetActive(true);
            }
            
            tiempoFuera -= Time.deltaTime;
            if(textoTiempoRestante != null)
            {
                textoTiempoRestante.gameObject.SetActive(true);
                textoTiempoRestante.text = "Tiempo restante: "+((int)tiempoFuera);
            }

            if (tiempoFuera <= 0f)
            {
                GameOver();
            }
        }
        else
        {
            if (noEstaVolando)
            {
                noEstaVolando = false;
                tiempoFuera = 5f;
                if (textoNoVolar != null) textoNoVolar.gameObject.SetActive(false);
                if (textoTiempoRestante != null) textoTiempoRestante.gameObject.SetActive(false);
            }
        }
    }

    public void IniciarJuego()
    {
        StopAllCoroutines();
        if (miAudio != null) miAudio.volume = 0.05f;
        if (inputNombre != null && textoNombre != null)
        {
            string nombre = inputNombre.text.Trim();

            if (nombre != "")
            {
                PlayerPrefs.SetString("NombreJugador", nombre);
                PlayerPrefs.Save();
            }
            else
            {
                nombre = PlayerPrefs.GetString("NombreJugador", "");
            }

            textoNombre.text = "Nombre: " + nombre;
        }

        if (objetoMenu != null)
            objetoMenu.SetActive(false);


        if (uiJuego != null) uiJuego.SetActive(true);

        Time.timeScale = 1f;

        IniciarMusica();
    }


    void AplicarDificultad()
    {
        int dif = PlayerPrefs.GetInt("DificultadElegida", 0);

        if (dif == 1) velocidad = 15f;      // Intermedio
        else if (dif == 2) velocidad = 20f; // Difícil
        else velocidad = 13f;               // Fácil

        velocidadOriginal = velocidad;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            if (sonidoExplosion != null)
            {
                StartCoroutine(ManagerMusic());
                AudioSource.PlayClipAtPoint(sonidoExplosion, transform.position, 1f);
            }

            if (prefabExplosion != null)
                Instantiate(prefabExplosion, transform.position, Quaternion.identity);

            PerderVida();
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Moneda"))
        {
            if (sonidoMoneda != null)
                AudioSource.PlayClipAtPoint(sonidoMoneda, transform.position);

            SumarPuntos();
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("PowerUp"))
        {
            if (sonidoPowerUp != null)
                AudioSource.PlayClipAtPoint(sonidoPowerUp, transform.position);

            if (prefabEfectoPowerUp != null)
                Instantiate(prefabEfectoPowerUp, transform.position, Quaternion.identity);

            ActivarPowerUp();
            Destroy(other.gameObject);
        }
    }

    IEnumerator ManagerMusic()
    {
        float volumenOriginal = miAudio.volume;

        // Baja la música gradualmente en 0.2 segundos
        float tiempoBajada = 0.2f;
        float elapsed = 0f;
        while (elapsed < tiempoBajada)
        {
            elapsed += Time.deltaTime;
            miAudio.volume = Mathf.Lerp(volumenOriginal, 0.001f, elapsed / tiempoBajada);
            yield return null;
        }

        // Espera que suene la explosión
        yield return new WaitForSeconds(0.5f);

        // Sube la música gradualmente en 0.5 segundos
        float tiempoSubida = 0.5f;
        elapsed = 0f;
        while (elapsed < tiempoSubida)
        {
            elapsed += Time.deltaTime;
            miAudio.volume = Mathf.Lerp(0.001f, volumenOriginal, elapsed / tiempoSubida);
            yield return null;
        }

        miAudio.volume = volumenOriginal;
    }

    void PerderVida()
    {
        // 1. Restamos uno a la variable vida
        vida--;

        ActualizarVida();

        // 3. Comprobamos si el jugador ha muerto
        if (vida <= 0)
        {
            GameOver();
        }
    }

    void ActualizarVida()
    {
        if (textoVida != null)
        {
            // 1. Empezamos la frase con la palabra "Vida: "
            string resultado = "Vida: ";

            // 2. Le vamos pegando los corazones a esa frase
            for (int i = 0; i < vida; i++)
            {
                resultado += "♥";
            }

            // 3. Mostramos la frase completa (Ejemplo: "Vida: ♥♥♥")
            textoVida.text = resultado;
        }
    }
    void GameOver()
    {
        bool esRecord = ScoreManager.GuardarPartida(puntos);

        if (miAudio != null)
            miAudio.Stop();

        if (gameOverMenu != null)
            gameOverMenu.SetActive(true);

        if (textoGameOver != null)
            textoGameOver.gameObject.SetActive(true);


        if (textoPuntuacionFinal != null)
        {
            textoPuntuacionFinal.gameObject.SetActive(true);
            textoPuntuacionFinal.text = "Puntuación final: " + puntos;
        }

        if (textoMejorPuntuacion != null)
        {
            textoMejorPuntuacion.gameObject.SetActive(true);
            textoMejorPuntuacion.text = "Mejor puntuación: " + ScoreManager.MejorPuntuacion;
        }

        if (textoNuevoRecord != null)
            textoNuevoRecord.gameObject.SetActive(esRecord);

        if(textoNoVolar != null) textoNoVolar.gameObject.SetActive(false);

        if(textoTiempoRestante != null) textoTiempoRestante.gameObject.SetActive(false);

        buttonReiniciar.gameObject.SetActive(true);
        Time.timeScale = 0f;

        if (uiJuego != null) uiJuego.SetActive(false);
    }

    void SumarPuntos()
    {
        puntos++;
        if (textoPuntos != null)
            textoPuntos.text = "Puntos: " + puntos;

        ActualizarMensajes();
    }

    void ActivarPowerUp()
    {
        if (!tienePowerUp)
        {
            velocidad = velocidadOriginal * 1.3f;
            fuerzaSalto = saltoOriginal * 1.3f;
            multiplicadorGravedad = gravedadOriginal * 1.5f;
            tienePowerUp = true;
        }
        else
        {
            velocidad += (velocidadOriginal * 0.1f);
            velocidad = Mathf.Min(velocidad, velocidadOriginal * 2f);
        }

        if (estelaVelocidad != null)
            estelaVelocidad.enabled = true;

        CancelInvoke("DesactivarPowerUp");
        Invoke("DesactivarPowerUp", 5f);
    }

    void DesactivarPowerUp()
    {
        velocidad = velocidadOriginal;
        fuerzaSalto = saltoOriginal;
        multiplicadorGravedad = gravedadOriginal;
        tienePowerUp = false;

        if (estelaVelocidad != null)
        {
            estelaVelocidad.Clear();
            estelaVelocidad.enabled = false;
        }
    }
    public void IniciarMusica()
    {
        if (miAudio != null)
        {
            // 0.2f es un volumen mucho más profesional para música de fondo
            miAudio.volume = 0.05f;
            // Esto es un seguro de vida: asegura que sea 2D
            miAudio.spatialBlend = 0f;

            if (!miAudio.isPlaying)
            {
                miAudio.Play();
            }
        }
    }
    void ActualizarMensajes()
    {
        // Solo entramos en la lógica de mensajes si el jugador tiene 50 puntos o más
        if (puntos >= 50)
        {
            // 300 PUNTOS - FINAL
            if (puntos >= 300)
            {
                mensajeMotivador.text = "¡NIVEL DIOS ALCANZADO!";
                FinalizarJuego();
            }


            // 200 PUNTOS
            else if (puntos >= 200 && ultimoHitoAlcanzado < 200)
            {
                mensajeMotivador.text = "¡ESTO ES IMPOSIBLE!";
                ultimoHitoAlcanzado = 200;
                MostrarMensajeTemporal();
            }
            // 150 PUNTOS
            else if (puntos >= 150 && ultimoHitoAlcanzado < 150)
            {
                mensajeMotivador.text = "¡VUELAS COMO LOS ÁNGELES!";
                ultimoHitoAlcanzado = 150;
                MostrarMensajeTemporal();
            }
            // 100 PUNTOS
            else if (puntos >= 100 && ultimoHitoAlcanzado < 100)
            {
                mensajeMotivador.text = "¡CUIDADO, PRODIGIO A LA VISTA!";
                ultimoHitoAlcanzado = 100;
                MostrarMensajeTemporal();
            }
            // 50 PUNTOS - EL PRIMER MENSAJE
            else if (puntos >= 50 && ultimoHitoAlcanzado < 50)
            {
                mensajeMotivador.text = "¡LO ESTÁS DOMINANDO!";
                ultimoHitoAlcanzado = 50;
                MostrarMensajeTemporal();
            }
        }
    }

    // Función auxiliar para no repetir código de limpieza
    void MostrarMensajeTemporal()
    {
        CancelInvoke("LimpiarMensaje"); // Cancela si había un borrado pendiente
        Invoke("LimpiarMensaje", 5f);   // Borra el texto en 2 segundos
    }

    void LimpiarMensaje()
    {
        mensajeMotivador.text = "";
    }

    void FinalizarJuego()
    {
        Debug.Log("Has ganado el juego");
        Time.timeScale = 0f; // Congela el juego
        // Aquí podrías activar un panel de "¡HAS GANADO!"
    }

    public void SalirJuego()
    {
        Application.Quit();
    }
}