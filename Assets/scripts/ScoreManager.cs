using UnityEngine;

public static class ScoreManager
{
    const string KEY_MEJOR   = "MejorPuntuacion";
    const string KEY_ULTIMA  = "UltimaPuntuacion";

    public static int MejorPuntuacion  => PlayerPrefs.GetInt(KEY_MEJOR,  0);
    public static int UltimaPuntuacion => PlayerPrefs.GetInt(KEY_ULTIMA, 0);

    // Guarda la partida y devuelve true si es nuevo récord
    public static bool GuardarPartida(int puntos)
    {
        PlayerPrefs.SetInt(KEY_ULTIMA, puntos);
        bool esRecord = puntos > MejorPuntuacion;
        if (esRecord)
            PlayerPrefs.SetInt(KEY_MEJOR, puntos);
        PlayerPrefs.Save();
        return esRecord;
    }

    public static void BorrarDatos()
    {
        PlayerPrefs.DeleteKey(KEY_MEJOR);
        PlayerPrefs.DeleteKey(KEY_ULTIMA);
        PlayerPrefs.Save();
    }
}
