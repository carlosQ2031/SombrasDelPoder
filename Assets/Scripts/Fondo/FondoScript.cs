using UnityEngine;

public class FondoScript : MonoBehaviour
{
    public Transform jugador;
    public float factorMovimiento = 0.5f;

    private Vector3 offsetInicial;

    void Start()
    {
        // Guarda la distancia inicial entre el fondo y el jugador
        offsetInicial = transform.position - jugador.position;
    }

    void LateUpdate()
    {
        if (jugador != null)
        {
            // Mantiene el offset original, aplicando el movimiento con suavidad
            transform.position = new Vector3(
                (jugador.position.x * factorMovimiento) + offsetInicial.x,
                transform.position.y,
                transform.position.z
            );
        }
    }
}
