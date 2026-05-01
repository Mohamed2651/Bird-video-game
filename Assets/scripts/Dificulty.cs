using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void SeleccionarDificultad(int dificultad)
    {
        // 1. Guardamos la dificultad en la "memoria" del juego
        PlayerPrefs.SetInt("DificultadElegida", dificultad);
        
        // 2. IMPORTANTE: Ponemos el tiempo a 1 ANTES de desactivar nada
        Time.timeScale = 1f;
        
        // 3. Desactivamos el menú
        gameObject.SetActive(false);
        
    }

    public void ReiniciarJuego()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}