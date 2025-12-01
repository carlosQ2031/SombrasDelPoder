using UnityEngine;
using UnityEngine.UI;
using Unity.Cinemachine;

public class CambiarPersonaje : MonoBehaviour
{
    [Header("Jugadores")]
    public GameObject player1;
    public GameObject player2;
    public GameObject player3;

    [Header("Cámara")]
    public CinemachineCamera camaraCinemachine;

    [Header("UI")]
    public Image imgPlayer1;
    public Image imgPlayer2;
    public Image imgPlayer3;

    private GameObject jugadorActivo;

    public float doctorOffsetY = 0f;

    void Start()
    {
        jugadorActivo = player1;
        ActivarSolo(jugadorActivo);
        ActualizarUI(jugadorActivo);

        Debug.Log($"[START] Jugador inicial: {jugadorActivo.name} | Pos: {jugadorActivo.transform.position}");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) CambiarJugador(player1);
        else if (Input.GetKeyDown(KeyCode.Alpha2)) CambiarJugador(player2);
        else if (Input.GetKeyDown(KeyCode.Alpha3)) CambiarJugador(player3);
    }

    void CambiarJugador(GameObject nuevoJugador)
    {
        if (nuevoJugador == jugadorActivo)
        {
            Debug.Log($"[IGNORADO] Ya estás usando {nuevoJugador.name}");
            return;
        }

        Vector3 pos = jugadorActivo.transform.position;
        Debug.Log($"[CAMBIO] De {jugadorActivo.name} Pos: {pos} → A {nuevoJugador.name}");

        jugadorActivo.SetActive(false);

        nuevoJugador.SetActive(true);

        // Congelar física ANTES de moverlo
        Rigidbody2D rb = nuevoJugador.GetComponent<Rigidbody2D>();
        float prevGravity = 0f;

        if (rb != null)
        {
            prevGravity = rb.gravityScale;
            rb.gravityScale = 0;        // evita el micro-caída
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        Vector3 newPos = pos;

        if (nuevoJugador.name == "Doctor1")
        {
            newPos.y += doctorOffsetY;
            Debug.Log($"[DOCTOR OFFSET] Y+={doctorOffsetY}");
        }

        nuevoJugador.transform.position = newPos;

        Debug.Log($"[POS FINAL] {nuevoJugador.name} = {nuevoJugador.transform.position}");

        // Restaurar gravedad después de posicionarlo exactamente
        if (rb != null)
            rb.gravityScale = prevGravity;

        jugadorActivo = nuevoJugador;

        if (camaraCinemachine != null)
            camaraCinemachine.Follow = jugadorActivo.transform;

        ActualizarUI(jugadorActivo);

        Debug.Log($"[FINAL] Activo={jugadorActivo.name} | Pos={jugadorActivo.transform.position}");
    }

    void ActivarSolo(GameObject objetivo)
    {
        player1.SetActive(objetivo == player1);
        player2.SetActive(objetivo == player2);
        player3.SetActive(objetivo == player3);

        if (camaraCinemachine != null)
            camaraCinemachine.Follow = objetivo.transform;
    }

    void ActualizarUI(GameObject activo)
    {
        imgPlayer1.color = (activo == player1) ? Color.white : Color.gray;
        imgPlayer2.color = (activo == player2) ? Color.white : Color.gray;
        imgPlayer3.color = (activo == player3) ? Color.white : Color.gray;
    }
}
