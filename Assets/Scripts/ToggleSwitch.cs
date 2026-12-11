using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class ToggleSwitch : MonoBehaviour
{
    [Header("Referencias UI")]
    [SerializeField] private RectTransform handle;
    [SerializeField] private Image fondo;

    [Header("Colores")]
    [SerializeField] private bool usarColoresModernos = true;
    [SerializeField] private Color colorActivo = new Color(0.20f, 0.78f, 0.35f, 1f);
    [SerializeField] private Color colorInactivo = new Color(0.28f, 0.30f, 0.35f, 0.92f);
    [SerializeField] private Color colorHandle = Color.white;

    [Header("Animación")]
    [SerializeField] private float velocidad = 14f;
    [SerializeField] private float escalaAlPulsar = 1.12f;

    [Header("Tamaño Adaptativo (Tablet / Móvil)")]
    [SerializeField] private bool ajustarTamanoPorDispositivo = true;
    [SerializeField] private float factorTamanoTablet = 1.85f;
    [SerializeField] private float factorTamanoMovil = 1.40f;
    [SerializeField] private float pulgadasMinimasTablet = 6.8f;

    [Header("Safe Area (Móvil / Tablet)")]
    [SerializeField] private bool ajustarASafeArea = true;
    [SerializeField] private Vector2 margenExtra = new Vector2(20f, 20f);

    private Toggle toggle;
    private RectTransform rectTransform;
    private Canvas canvasPadre;
    private Vector2 posIzquierda;
    private Vector2 posDerecha;
    private Vector2 posicionBase;
    private Vector3 escalaBase;
    private float escalaAdaptativa = 1f;
    private Rect ultimaSafeArea;
    private Vector2Int ultimaResolucion;

    private float progreso; // 0 = inactivo, 1 = activo
    private float escalaActual = 1f;
    private Image handleImage;

    void Awake()
    {
        toggle = GetComponent<Toggle>();
        rectTransform = GetComponent<RectTransform>();
        canvasPadre = GetComponentInParent<Canvas>();
        posicionBase = rectTransform.anchoredPosition;
        escalaBase = rectTransform.localScale;

        if (usarColoresModernos)
        {
            colorActivo = new Color(0.20f, 0.78f, 0.35f, 1f);
            colorInactivo = new Color(0.25f, 0.27f, 0.32f, 0.92f);
        }

        if (ajustarTamanoPorDispositivo)
        {
            AplicarTamanoAdaptativo();
        }

        AplicarGraficosModernos();
        CalcularPosicionesHandle();

        progreso = toggle.isOn ? 1f : 0f;
        AplicarEstadoVisual(progreso);

        toggle.onValueChanged.AddListener(OnToggleChanged);

        if (ajustarASafeArea)
        {
            AplicarSafeArea();
        }
    }

    void Update()
    {
        if (Screen.safeArea != ultimaSafeArea || Screen.width != ultimaResolucion.x || Screen.height != ultimaResolucion.y)
        {
            if (ajustarTamanoPorDispositivo)
            {
                AplicarTamanoAdaptativo();
            }

            if (ajustarASafeArea)
            {
                AplicarSafeArea();
            }
        }

        float objetivo = toggle.isOn ? 1f : 0f;
        if (!Mathf.Approximately(progreso, objetivo))
        {
            progreso = Mathf.MoveTowards(progreso, objetivo, Time.unscaledDeltaTime * (velocidad * 0.45f));
            float suavizado = Mathf.SmoothStep(0f, 1f, progreso);
            AplicarEstadoVisual(suavizado);
        }

        if (handle != null && !Mathf.Approximately(escalaActual, 1f))
        {
            escalaActual = Mathf.Lerp(escalaActual, 1f, Time.unscaledDeltaTime * velocidad);
            handle.localScale = Vector3.one * escalaActual;
        }
    }

    private void OnToggleChanged(bool activo)
    {
        escalaActual = escalaAlPulsar;
    }

    private void AplicarTamanoAdaptativo()
    {
        if (rectTransform == null || Screen.width <= 0 || Screen.height <= 0) return;

        float dpi = Screen.dpi > 0f ? Screen.dpi : 160f;
        float anchoPulgadas = Screen.width / dpi;
        float altoPulgadas = Screen.height / dpi;
        float diagonalPulgadas = Mathf.Sqrt(anchoPulgadas * anchoPulgadas + altoPulgadas * altoPulgadas);

        bool esTablet = Screen.dpi > 0f
            ? diagonalPulgadas >= pulgadasMinimasTablet
            : Mathf.Min(Screen.width, Screen.height) >= 1000;

        float factorDispositivo = esTablet ? factorTamanoTablet : factorTamanoMovil;
        float factorDensidad = dpi / 160f;
        float factorCanvas = (canvasPadre != null && canvasPadre.scaleFactor > 0f) ? canvasPadre.scaleFactor : 1f;

        escalaAdaptativa = Mathf.Clamp((factorDispositivo * factorDensidad) / factorCanvas, 1f, 4.5f);
        rectTransform.localScale = escalaBase * escalaAdaptativa;
    }

    private void CalcularPosicionesHandle()
    {
        if (fondo == null || handle == null) return;

        float padding = Mathf.Max(4f, (fondo.rectTransform.rect.height - handle.rect.height) * 0.5f);
        float margen = (fondo.rectTransform.rect.width - handle.rect.width) * 0.5f - padding * 0.15f;
        posIzquierda = new Vector2(-margen, 0f);
        posDerecha = new Vector2(margen, 0f);
    }

    private void AplicarEstadoVisual(float t)
    {
        if (handle != null)
        {
            handle.anchoredPosition = Vector2.Lerp(posIzquierda, posDerecha, t);
        }

        if (fondo != null)
        {
            fondo.color = Color.Lerp(colorInactivo, colorActivo, t);
        }
    }

    private void AplicarSafeArea()
    {
        if (rectTransform == null) return;

        ultimaSafeArea = Screen.safeArea;
        ultimaResolucion = new Vector2Int(Screen.width, Screen.height);

        if (Screen.width <= 0 || Screen.height <= 0) return;

        float factorEscala = (canvasPadre != null && canvasPadre.scaleFactor > 0f) ? canvasPadre.scaleFactor : 1f;

        // Distancia desde el borde izquierdo y superior de la pantalla hasta el Safe Area en píxeles
        float insetIzquierdoPx = ultimaSafeArea.xMin;
        float insetSuperiorPx = Screen.height - ultimaSafeArea.yMax;

        // Convertir a unidades del Canvas
        float offsetX = (insetIzquierdoPx / factorEscala) + margenExtra.x;
        float offsetY = (insetSuperiorPx / factorEscala) + margenExtra.y;

        // Compensar la distancia desde el pivote del Toggle hasta el borde visible del fondo tras escalar
        float mitadAnchoVisible = (fondo != null ? fondo.rectTransform.rect.width * 0.5f + 46f : rectTransform.rect.width * 0.5f) * rectTransform.localScale.x;
        float mitadAltoVisible = (fondo != null ? Mathf.Max(0f, fondo.rectTransform.rect.height * 0.5f - 8.6f) : rectTransform.rect.height * 0.5f) * rectTransform.localScale.y;

        float posX = Mathf.Max(posicionBase.x, offsetX + mitadAnchoVisible);
        float posY = Mathf.Min(posicionBase.y, -(offsetY + mitadAltoVisible));

        rectTransform.anchoredPosition = new Vector2(posX, posY);
    }

    private void AplicarGraficosModernos()
    {
        if (fondo != null)
        {
            int ancho = Mathf.Clamp(Mathf.RoundToInt(fondo.rectTransform.rect.width), 64, 512);
            int alto = Mathf.Clamp(Mathf.RoundToInt(fondo.rectTransform.rect.height), 32, 256);
            fondo.sprite = CrearSpriteCapsula(ancho * 4, alto * 4);
            fondo.type = Image.Type.Simple;
            fondo.preserveAspect = false;
        }

        if (handle != null)
        {
            handleImage = handle.GetComponent<Image>();
            if (handleImage != null)
            {
                int tamano = Mathf.Clamp(Mathf.RoundToInt(Mathf.Max(handle.rect.width, handle.rect.height)), 32, 256);
                handleImage.sprite = CrearSpriteCirculo(tamano * 4);
                handleImage.color = colorHandle;
                handleImage.type = Image.Type.Simple;
            }
        }
    }

    private Sprite CrearSpriteCapsula(int ancho, int alto)
    {
        Texture2D tex = new Texture2D(ancho, alto, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float radio = alto * 0.5f;
        float centroIzq = radio;
        float centroDer = ancho - radio;
        float centroY = alto * 0.5f;

        Color[] pixeles = new Color[ancho * alto];

        for (int y = 0; y < alto; y++)
        {
            for (int x = 0; x < ancho; x++)
            {
                float dx = 0f;
                if (x < centroIzq) dx = centroIzq - x;
                else if (x > centroDer) dx = x - centroDer;

                float dy = y - centroY;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Clamp01(radio - dist);

                pixeles[y * ancho + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        tex.SetPixels(pixeles);
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, ancho, alto), new Vector2(0.5f, 0.5f), 100f);
    }

    private Sprite CrearSpriteCirculo(int tamano)
    {
        Texture2D tex = new Texture2D(tamano, tamano, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float centro = tamano * 0.5f;
        float radio = centro - 2f;

        Color[] pixeles = new Color[tamano * tamano];

        for (int y = 0; y < tamano; y++)
        {
            for (int x = 0; x < tamano; x++)
            {
                float dx = x - centro;
                float dy = y - centro;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Clamp01(radio - dist);

                pixeles[y * tamano + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        tex.SetPixels(pixeles);
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, tamano, tamano), new Vector2(0.5f, 0.5f), 100f);
    }
}
