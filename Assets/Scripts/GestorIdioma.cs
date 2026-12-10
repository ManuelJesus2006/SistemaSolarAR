using System;
using TMPro;
using UnityEngine;

/// <summary>
/// Gestiona el idioma activo de la aplicación ("es", "en" o "fr") y recuerda la elección del usuario.
/// </summary>
public class GestorIdioma : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown dropdownIdioma;

    // Evento para avisar a la interfaz cuando cambia el idioma
    public static event Action<string> OnIdiomaCambiado;

    public static string IdiomaActual { get; private set; } = "es";

    private static readonly string[] Codigos = { "es", "en", "fr" };

    void Awake()
    {
        // Si hay un idioma guardado lo usamos; si no, detectamos el del dispositivo
        string guardado = GuardadoAjustes.Cargar().idioma;
        if (!string.IsNullOrEmpty(guardado))
        {
            Aplicar(guardado);
        }
        else
        {
            string codigoSistema = Application.systemLanguage switch
            {
                SystemLanguage.English => "en",
                SystemLanguage.French => "fr",
                _ => "es"
            };
            Aplicar(codigoSistema);
        }
    }

    void Start()
    {
        if (dropdownIdioma == null)
            dropdownIdioma = GetComponent<TMP_Dropdown>();

        // Sincronizamos la opción seleccionada en el desplegable sin disparar un cambio extra
        if (dropdownIdioma != null)
        {
            int indice = Array.IndexOf(Codigos, IdiomaActual);
            if (indice >= 0)
                dropdownIdioma.SetValueWithoutNotify(indice);
        }
    }

    // Llamar desde el evento OnValueChanged(int) del TMP_Dropdown:
    // 0 = Español, 1 = English, 2 = Français
    public void CambiarPorIndice(int indice)
    {
        if (indice < 0 || indice >= Codigos.Length) return;
        Cambiar(Codigos[indice]);
    }

    // Llamar desde código o botones si se desea cambiar directamente por código ("es", "en", "fr")
    public void Cambiar(string codigo)
    {
        Aplicar(codigo);

        AjustesUsuario ajustes = GuardadoAjustes.Cargar();
        ajustes.idioma = IdiomaActual;
        GuardadoAjustes.Guardar(ajustes);
    }

    private void Aplicar(string codigo)
    {
        if (string.IsNullOrEmpty(codigo)) return;

        string normalizado = codigo.Trim().ToLowerInvariant();
        if (normalizado != "es" && normalizado != "en" && normalizado != "fr")
            normalizado = "es";

        IdiomaActual = normalizado;
        OnIdiomaCambiado?.Invoke(IdiomaActual);
    }
}
