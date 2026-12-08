using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class ToggleSwitch : MonoBehaviour
{
    [SerializeField] private RectTransform handle;
    [SerializeField] private Image fondo;
    [SerializeField] private Color colorActivo = new Color(0.2f, 0.8f, 0.3f);
    [SerializeField] private Color colorInactivo = new Color(0.6f, 0.6f, 0.6f);
    [SerializeField] private float velocidad = 12f;

    private Toggle toggle;
    private Vector2 posIzquierda;
    private Vector2 posDerecha;

    void Awake()
    {
        toggle = GetComponent<Toggle>();

        float margen = (fondo.rectTransform.rect.width - handle.rect.width) / 2f;
        posIzquierda = new Vector2(-margen, 0);
        posDerecha = new Vector2(margen, 0);

        // Estado inicial sin animación
        AplicarEstado(toggle.isOn, true);
        toggle.onValueChanged.AddListener(valor => AplicarEstado(valor, false));
    }

    void Update()
    {
        // Animación suave hacia la posición objetivo
        Vector2 destino = toggle.isOn ? posDerecha : posIzquierda;
        handle.anchoredPosition = Vector2.Lerp(handle.anchoredPosition, destino, Time.unscaledDeltaTime * velocidad);

        Color colorDestino = toggle.isOn ? colorActivo : colorInactivo;
        fondo.color = Color.Lerp(fondo.color, colorDestino, Time.unscaledDeltaTime * velocidad);
    }

    void AplicarEstado(bool activo, bool instantaneo)
    {
        if (!instantaneo) return;
        handle.anchoredPosition = activo ? posDerecha : posIzquierda;
        fondo.color = activo ? colorActivo : colorInactivo;
    }
}