using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

/// <summary>
/// Permite rotar el sistema solar con un dedo y hacer zoom con pellizco de dos dedos.
/// </summary>
public class GestosSistemaSolar : MonoBehaviour
{
    [SerializeField] private float velocidadRotacion = 0.3f;
    [SerializeField] private float velocidadZoom = 0.001f;
    [SerializeField] private float escalaMin = 0.3f;
    [SerializeField] private float escalaMax = 3f;

    void OnEnable() => EnhancedTouchSupport.Enable();
    void OnDisable() => EnhancedTouchSupport.Disable();

    void Update()
    {
        var toques = Touch.activeTouches;
        if (toques.Count == 0) return;

        // Ignoramos toques sobre botones o paneles de la interfaz
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject(toques[0].touchId))
            return;

        if (toques.Count == 1)
        {
            // Rotación horizontal sobre el eje vertical local
            float giro = -toques[0].delta.x * velocidadRotacion;
            transform.Rotate(Vector3.up, giro, Space.Self);
        }
        else if (toques.Count == 2)
        {
            // Zoom calculando la variación de distancia entre ambos dedos
            Vector2 a = toques[0].screenPosition;
            Vector2 b = toques[1].screenPosition;
            Vector2 aPrev = a - toques[0].delta;
            Vector2 bPrev = b - toques[1].delta;

            float diferencia = (a - b).magnitude - (aPrev - bPrev).magnitude;
            float escala = Mathf.Clamp(
                transform.localScale.x + diferencia * velocidadZoom,
                escalaMin, escalaMax);
            transform.localScale = Vector3.one * escala;
        }
    }
}
