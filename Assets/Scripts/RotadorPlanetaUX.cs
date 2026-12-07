using UnityEngine;
using UnityEngine.EventSystems;

public class RotadorPlanetaUI : MonoBehaviour, IDragHandler
{
    [SerializeField] private Transform planetaUI; // Arrastra aquí ModeloPlaneta_UI
    [SerializeField] private float sensibilidad = 0.4f;

    public void OnDrag(PointerEventData eventData)
    {
        if (planetaUI == null) return;

        // Giro horizontal (izquierda/derecha)
        planetaUI.Rotate(Vector3.up, -eventData.delta.x * sensibilidad, Space.World);
        
        // Giro vertical (arriba/abajo) — borra esta línea si solo lo quieres horizontal
        planetaUI.Rotate(Vector3.right, eventData.delta.y * sensibilidad, Space.World);
    }
}