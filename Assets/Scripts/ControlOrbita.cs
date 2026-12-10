using UnityEngine;

public class ControlOrbita : MonoBehaviour
{
    private Orbita[] orbitas;
    private RotacionPropia[] rotaciones;
    private bool activo = true;

    void Awake()
    {
        InicializarComponentes();
    }

    void Start()
    {
        SetOrbitas(activo);
    }

    private void InicializarComponentes()
    {
        if (orbitas == null)
            orbitas = GetComponentsInChildren<Orbita>(true);
        if (rotaciones == null)
            rotaciones = GetComponentsInChildren<RotacionPropia>(true);
    }

    // Llamar desde el Toggle de la UI
    public void SetOrbitas(bool valor)
    {
        InicializarComponentes();
        activo = valor;
        foreach (var o in orbitas)
            o.enOrbita = valor;
        foreach (var r in rotaciones)
            r.activo = valor;
    }

    // Alternativa: botón que alterna
    public void Alternar()
    {
        SetOrbitas(!activo);
    }
}