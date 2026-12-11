using UnityEngine;

public class RotacionPropia : MonoBehaviour
{
    [SerializeField] private Vector3 eje = Vector3.up;
    [SerializeField] private float velocidad = 30f; // grados por segundo
    public bool activo = true;

    void Update()
    {
        if (!activo) return;
        transform.Rotate(eje, velocidad * Time.deltaTime, Space.Self);
    }
}