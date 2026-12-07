using UnityEngine;
using System.Collections;

public class AnimacionPanel : MonoBehaviour
{
    public float duracion = 0.3f;
    private RectTransform rect;
    private Vector2 posAbierta;
    private bool inicializado = false;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        posAbierta = rect.anchoredPosition;
        inicializado = true;
    }

    void OnEnable()
    {
        if (!inicializado) return;
        StopAllCoroutines();
        StartCoroutine(Animar(true));
    }

    public void Cerrar()
    {
        if (!gameObject.activeInHierarchy) return;
        StopAllCoroutines();
        StartCoroutine(Animar(false));
    }

    private IEnumerator Animar(bool abrir)
    {
        Vector2 posCerrada = new Vector2(posAbierta.x, posAbierta.y - rect.rect.height);
        Vector2 origen = abrir ? posCerrada : rect.anchoredPosition;
        Vector2 destino = abrir ? posAbierta : posCerrada;

        if (abrir) rect.anchoredPosition = origen;

        float tiempo = 0f;
        while (tiempo < duracion)
        {
            tiempo += Time.unscaledDeltaTime;
            float progreso = Mathf.Clamp01(tiempo / duracion);
            
            // Curva Ease-Out cúbica: empieza rápido de golpe y va frenando suave
            float t = 1f - Mathf.Pow(1f - progreso, 3f);
            
            rect.anchoredPosition = Vector2.Lerp(origen, destino, t);
            yield return null;
        }

        rect.anchoredPosition = destino;

        // Si estaba cerrando, desactiva el panel al terminar de bajar
        if (!abrir)
        {
            gameObject.SetActive(false);
        }
    }
}