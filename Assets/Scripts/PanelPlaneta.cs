using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Muestra en el panel de información el nombre, datos físicos y descripción del planeta seleccionado.
/// </summary>
public class PanelPlaneta : MonoBehaviour
{
    [Header("Referencias de texto")]
    [SerializeField] private TMP_Text txtNombre;
    [SerializeField] private TMP_Text txtDatos;
    [SerializeField] private TMP_Text txtDescripcion; // Opcional: si no se asigna, se muestra dentro de txtDatos

    private ScrollRect scrollRect;
    private string planetaActualId;

    void Awake()
    {
        scrollRect = GetComponentInChildren<ScrollRect>(true);
    }

    void OnEnable()
    {
        GestorIdioma.OnIdiomaCambiado += AlCambiarIdioma;
    }

    void OnDisable()
    {
        GestorIdioma.OnIdiomaCambiado -= AlCambiarIdioma;
    }

    /// <summary>
    /// Carga la información del planeta (por ID del JSON o nombre del objeto) y abre el panel.
    /// </summary>
    public void Mostrar(string idONombre)
    {
        DatosPlaneta datos = GestorDatos.Instancia.Obtener(idONombre);
        if (datos == null)
        {
            Debug.LogWarning($"Planeta sin datos en JSON: {idONombre}");
            return;
        }

        planetaActualId = datos.id;
        ActualizarTextos(datos);

        // Volvemos el scroll arriba del todo al abrir un planeta nuevo
        if (scrollRect != null)
            scrollRect.verticalNormalizedPosition = 1f;

        if (!gameObject.activeSelf)
            gameObject.SetActive(true);
    }

    private void AlCambiarIdioma(string _)
    {
        if (string.IsNullOrEmpty(planetaActualId) || !gameObject.activeInHierarchy) return;

        DatosPlaneta datos = GestorDatos.Instancia.Obtener(planetaActualId);
        if (datos != null)
            ActualizarTextos(datos);
    }

    private void ActualizarTextos(DatosPlaneta d)
    {
        string idioma = GestorIdioma.IdiomaActual;
        CultureInfo cultura = idioma switch
        {
            "en" => CultureInfo.GetCultureInfo("en-US"),
            "fr" => CultureInfo.GetCultureInfo("fr-FR"),
            _ => CultureInfo.GetCultureInfo("es-ES")
        };

        string nombre = ObtenerTextoLocalizado(idioma, d.nombre, d.nombreEn, d.nombreFr);
        string descripcion = ObtenerTextoLocalizado(idioma, d.descripcion, d.descripcionEn, d.descripcionFr);

        if (txtNombre != null)
            txtNombre.text = nombre;

        string fichaDatos = FormatearFicha(d, idioma, cultura);

        if (txtDescripcion != null)
        {
            // Si hay dos cajas de texto separadas, cada una recibe lo suyo
            if (txtDatos != null) txtDatos.text = fichaDatos;
            txtDescripcion.text = descripcion;
        }
        else if (txtDatos != null)
        {
            // Si solo existe Txt_Datos, unimos la ficha técnica y la descripción de forma ordenada
            string tituloDescripcion = idioma switch
            {
                "en" => "DESCRIPTION",
                "fr" => "DESCRIPTION",
                _ => "DESCRIPCIÓN"
            };
            txtDatos.text = $"{fichaDatos}\n\n<b>{tituloDescripcion}</b>\n{descripcion}";
        }
    }

    private static string ObtenerTextoLocalizado(string idioma, string es, string en, string fr)
    {
        return idioma switch
        {
            "en" => !string.IsNullOrEmpty(en) ? en : es,
            "fr" => !string.IsNullOrEmpty(fr) ? fr : es,
            _ => es
        };
    }

    private string FormatearFicha(DatosPlaneta d, string idioma, CultureInfo cultura)
    {
        string diametro = d.diametroKm.ToString("#,##0.##", cultura);
        string distancia = d.distanciaSolMillonesKm.ToString("#,##0.##", cultura);
        string periodo = d.periodoOrbitalDias.ToString("#,##0.##", cultura);

        switch (idioma)
        {
            case "en":
                if (d.id == "sol")
                    return $"<b>KEY DATA</b>\n• <b>Diameter:</b> {diametro} km\n• <b>Type:</b> G-type main-sequence star";

                return $"<b>KEY DATA</b>\n" +
                       $"• <b>Diameter:</b> {diametro} km\n" +
                       $"• <b>Distance from Sun:</b> {distancia} million km\n" +
                       $"• <b>Orbital period:</b> {periodo} days";

            case "fr":
                if (d.id == "sol")
                    return $"<b>DONNÉES PRINCIPALES</b>\n• <b>Diamètre :</b> {diametro} km\n• <b>Type :</b> Étoile naine jaune";

                return $"<b>DONNÉES PRINCIPALES</b>\n" +
                       $"• <b>Diamètre :</b> {diametro} km\n" +
                       $"• <b>Distance du Soleil :</b> {distancia} millions de km\n" +
                       $"• <b>Période orbitale :</b> {periodo} jours";

            default:
                if (d.id == "sol")
                    return $"<b>DATOS PRINCIPALES</b>\n• <b>Diámetro:</b> {diametro} km\n• <b>Tipo:</b> Estrella enana amarilla";

                return $"<b>DATOS PRINCIPALES</b>\n" +
                       $"• <b>Diámetro:</b> {diametro} km\n" +
                       $"• <b>Distancia al Sol:</b> {distancia} millones de km\n" +
                       $"• <b>Período orbital:</b> {periodo} días";
        }
    }
}
