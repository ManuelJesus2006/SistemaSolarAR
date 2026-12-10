using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Representa los datos individuales de un planeta cargados desde el JSON.
/// </summary>
[Serializable]
public class DatosPlaneta
{
    public string id;
    public string nombre;
    public string nombreEn;
    public string nombreFr;
    public float diametroKm;
    public float distanciaSolMillonesKm;
    public float periodoOrbitalDias;
    public string descripcion;
    public string descripcionEn;
    public string descripcionFr;
}

/// <summary>
/// Contenedor raíz que coincide con la estructura del archivo planetas.json.
/// </summary>
[Serializable]
public class ListaPlanetas
{
    public DatosPlaneta[] planetas;
}

/// <summary>
/// Carga y almacena los datos de los planetas desde Resources/planetas.json.
/// </summary>
public class GestorDatos : MonoBehaviour
{
    private static GestorDatos instancia;

    // Permite acceder a los datos desde cualquier script sin necesidad de arrastrar referencias
    public static GestorDatos Instancia
    {
        get
        {
            if (instancia == null)
            {
                instancia = FindFirstObjectByType<GestorDatos>();
                if (instancia == null)
                {
                    // Si no existe en la escena, se crea automáticamente para evitar errores
                    var obj = new GameObject("GestorDatos");
                    instancia = obj.AddComponent<GestorDatos>();
                }
            }
            return instancia;
        }
    }

    private readonly Dictionary<string, DatosPlaneta> planetasPorId = new Dictionary<string, DatosPlaneta>();

    // Traduce los nombres en inglés de los GameObjects de Unity a los IDs del JSON
    private static readonly Dictionary<string, string> AliasUnityAId = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "Sun", "sol" },
        { "Mercury", "mercurio" },
        { "Venus", "venus" },
        { "Earth", "tierra" },
        { "Mars", "marte" },
        { "Jupiter", "jupiter" },
        { "Saturn", "saturno" },
        { "Uranus", "urano" },
        { "Neptune", "neptuno" }
    };

    void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        CargarDatos();
    }

    private void CargarDatos()
    {
        planetasPorId.Clear();

        TextAsset archivoJson = Resources.Load<TextAsset>("planetas");
        if (archivoJson == null)
        {
            Debug.LogError("No se encontró Assets/Resources/planetas.json");
            return;
        }

        ListaPlanetas lista = JsonUtility.FromJson<ListaPlanetas>(archivoJson.text);
        if (lista == null || lista.planetas == null)
        {
            Debug.LogError("El archivo planetas.json tiene un formato inválido.");
            return;
        }

        foreach (DatosPlaneta planeta in lista.planetas)
        {
            if (!string.IsNullOrEmpty(planeta.id))
                planetasPorId[planeta.id.ToLowerInvariant()] = planeta;
        }
    }

    /// <summary>
    /// Busca un planeta por su ID del JSON (ej. "tierra") o por su nombre en escena (ej. "Earth").
    /// </summary>
    public DatosPlaneta Obtener(string idONombre)
    {
        if (string.IsNullOrEmpty(idONombre)) return null;

        if (planetasPorId.Count == 0)
            CargarDatos();

        string clave = idONombre.Trim();

        // Si viene el nombre del GameObject en inglés (ej. "Saturn"), lo convertimos a su ID ("saturno")
        if (AliasUnityAId.TryGetValue(clave, out string idMapeado))
            clave = idMapeado;
        else
            clave = clave.ToLowerInvariant();

        planetasPorId.TryGetValue(clave, out DatosPlaneta datos);
        return datos;
    }
}
