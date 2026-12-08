using UnityEngine;

public class ControlOrbita : MonoBehaviour
{
    private Orbita[] orbitas;
    private bool activo = true;

    void Start()
    {
        orbitas = GetComponentsInChildren<Orbita>();
        SetOrbitas(activo);
    }

    // Llamar desde el Toggle de la UI
    public void SetOrbitas(bool valor)
    {
        activo = valor;
        foreach (var o in orbitas)
            o.enOrbita = valor;
    }

    // Alternativa: botón que alterna
    public void Alternar()
    {
        SetOrbitas(!activo);
    }
}
