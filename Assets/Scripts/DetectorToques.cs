using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class DetectorToques : MonoBehaviour
{
    public Camera aRCamera;
    public GameObject screenInfoPlaneta;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (aRCamera == null) aRCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        bool huboToque = false;
        Vector2 posicionPantalla = Vector2.zero;

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            // Ignorar si el dedo tocó un botón o panel de la UI
            int fingerId = Touchscreen.current.primaryTouch.touchId.ReadValue();
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(fingerId))
                return;

            posicionPantalla = Touchscreen.current.primaryTouch.position.ReadValue();
            huboToque = true;
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            // Ignorar si el clic fue sobre la UI
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            posicionPantalla = Mouse.current.position.ReadValue();
            huboToque = true;
        }

        if (!huboToque) return;

        // 2. Lanzar rayo desde la cámara hacia el punto tocado
        Ray rayo = aRCamera.ScreenPointToRay(posicionPantalla);
        if (Physics.Raycast(rayo, out RaycastHit impacto))
        {
            string nombrePlaneta = impacto.collider.gameObject.name;
            AlTocarPlaneta(nombrePlaneta, impacto.collider.gameObject);
        }
    }

    private void AlTocarPlaneta(string nombrePlaneta, GameObject gameObject)
    {
        Debug.Log("Planeta tocado: " + nombrePlaneta);
        if (screenInfoPlaneta != null) screenInfoPlaneta.SetActive(true);
    }

    public void CerrarPanel(){
        if (screenInfoPlaneta != null) screenInfoPlaneta.SetActive(false);
    }
}
