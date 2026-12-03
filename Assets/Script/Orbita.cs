using UnityEngine;

public class Orbita : MonoBehaviour
{
    [Tooltip("Grados por segundo")]
    public float velocidad = 20f;

    [HideInInspector] public bool enOrbita = true;

    void Update()
    {
        if (enOrbita)
            transform.Rotate(Vector3.up, velocidad * Time.deltaTime);
    }
}