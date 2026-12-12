using System;
using UnityEngine;

/// <summary>
/// Datos de configuración del usuario que se guardan entre sesiones.
/// </summary>
[Serializable]
public class AjustesUsuario
{
    public string idioma = "";
}

/// <summary>
/// Guarda y carga los ajustes del usuario de forma local usando PlayerPrefs.
/// </summary>
public static class GuardadoAjustes
{
    private const string ClaveAjustes = "SistemaSolarAR_Ajustes";

    public static AjustesUsuario Cargar()
    {
        if (!PlayerPrefs.HasKey(ClaveAjustes))
            return new AjustesUsuario();

        string json = PlayerPrefs.GetString(ClaveAjustes, "");
        if (string.IsNullOrEmpty(json))
            return new AjustesUsuario();

        AjustesUsuario ajustes = JsonUtility.FromJson<AjustesUsuario>(json);
        return ajustes ?? new AjustesUsuario();
    }

    public static void Guardar(AjustesUsuario ajustes)
    {
        if (ajustes == null) return;

        string json = JsonUtility.ToJson(ajustes);
        PlayerPrefs.SetString(ClaveAjustes, json);
        PlayerPrefs.Save();
    }
}
