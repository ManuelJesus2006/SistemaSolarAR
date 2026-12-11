using System;
using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class DetectorToques : MonoBehaviour
{
    public Camera aRCamera;
    public GameObject screenInfoPlaneta;
    public PanelPlaneta panelPlaneta;

    [Header("Visor 3D en UI")]
    public MeshRenderer renderPlanetaUI;
    public GameObject planeFinderObj;
    public GameObject anillosSaturno;
    public GameObject camaraVisor;

    void Start()
    {
        if (aRCamera == null) aRCamera = Camera.main;

        // Si no se asignó manualmente en el Inspector, lo buscamos en el propio panel
        if (panelPlaneta == null && screenInfoPlaneta != null)
            panelPlaneta = screenInfoPlaneta.GetComponent<PanelPlaneta>();
    }

    void Update()
    {
        bool huboToque = false;
        Vector2 posicionPantalla = Vector2.zero;

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            int fingerId = Touchscreen.current.primaryTouch.touchId.ReadValue();
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(fingerId))
                return;

            posicionPantalla = Touchscreen.current.primaryTouch.position.ReadValue();
            huboToque = true;
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            posicionPantalla = Mouse.current.position.ReadValue();
            huboToque = true;
        }

        if (!huboToque) return;

        Ray rayo = aRCamera.ScreenPointToRay(posicionPantalla);
        if (Physics.Raycast(rayo, out RaycastHit impacto))
        {
            string nombrePlaneta = impacto.collider.gameObject.name;
            AlTocarPlaneta(nombrePlaneta, impacto.collider.gameObject);
        }
    }

    private void AlTocarPlaneta(string nombrePlaneta, GameObject planetaTocado)
    {
        Debug.Log("Planeta tocado: " + nombrePlaneta);

        // Actualizar el material y reiniciar rotación en el visor 3D
        if (renderPlanetaUI != null && planetaTocado != null)
        {
            MeshRenderer renderOrigen = planetaTocado.GetComponentInChildren<MeshRenderer>();
            if (renderOrigen != null)
            {
                renderPlanetaUI.sharedMaterial = renderOrigen.sharedMaterial;
                renderPlanetaUI.transform.rotation = Quaternion.identity;
            }
        }

        //Movemos la camara y activamos los anillos de saturno según si es saturno o no
        if (nombrePlaneta == "Saturn")
        {
            camaraVisor.transform.position = new Vector3(500, 500, 500.6f);
            anillosSaturno.SetActive(true);
        }
        else
        {
            camaraVisor.transform.position = new Vector3(500, 500, 502);
            anillosSaturno.SetActive(false);
        }

        // Apaga el Plane Finder entero para que Vuforia deje de crear Anchors al arrastrar
        if (planeFinderObj != null) planeFinderObj.SetActive(false);

        // Cargar los datos del planeta tocado y mostrar el panel de información
        if (panelPlaneta == null && screenInfoPlaneta != null)
            panelPlaneta = screenInfoPlaneta.GetComponent<PanelPlaneta>();

        if (panelPlaneta != null)
            panelPlaneta.Mostrar(nombrePlaneta);
        else if (screenInfoPlaneta != null)
            screenInfoPlaneta.SetActive(true);
    }

    public void CerrarPanel()
    {
        if (screenInfoPlaneta != null) screenInfoPlaneta.GetComponent<AnimacionPanel>().Cerrar();
        // Vuelve a encender el Plane Finder al cerrar el panel
        if (planeFinderObj != null) planeFinderObj.SetActive(true);
    }
}