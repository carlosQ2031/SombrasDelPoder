using UnityEngine;
using UnityEngine.UI;
using Unity.Cinemachine;

public class CambiarPersonaje : MonoBehaviour
{
    // === Referencias a los personajes del juego ===
    [Header("Jugadores")]
    public GameObject player1;
    public GameObject player2;
    public GameObject player3;

    // === Referencia a la cámara Cinemachine ===
    [Header("Cámara")]
    public CinemachineCamera camaraCinemachine;

    // === Referencias a los íconos del HUD (interfaz) ===
    [Header("UI")]
    public Image imgPlayer1;
    public Image imgPlayer2;
    public Image imgPlayer3;

    // === Ajuste fino de altura al cambiar de personaje ===
    [Header("Ajustes de altura")]
    [Tooltip("Ajuste fino si algún personaje parece hundirse o flotar")]
    public float offsetY = 0.2f; // Suma pequeña para evitar que se hunda o flote

    // === Variable privada para saber quién está activo actualmente ===
    private GameObject jugadorActivo;

    // --- MÉTODO START ---
    // Se ejecuta una vez al iniciar el juego
    void Start()
    {
        jugadorActivo = player1;             // Inicia con el primer jugador activo
        ActivarSolo(jugadorActivo);          // Desactiva los demás jugadores
        ActualizarUI(player1);               // Actualiza el color de los íconos del HUD

        Debug.Log($"[Inicio] Jugador activo: {jugadorActivo.name}, posición: {jugadorActivo.transform.position}");
    }

    // --- MÉTODO UPDATE ---
    // Escucha las teclas 1, 2 y 3 para cambiar de personaje en tiempo real
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) CambiarJugador(player1);
        else if (Input.GetKeyDown(KeyCode.Alpha2)) CambiarJugador(player2);
        else if (Input.GetKeyDown(KeyCode.Alpha3)) CambiarJugador(player3);
    }

    // --- MÉTODO PRINCIPAL DE CAMBIO DE PERSONAJE ---
    void CambiarJugador(GameObject nuevoJugador)
    {
        // Si intentamos cambiar al mismo jugador, no hacemos nada
        if (nuevoJugador == jugadorActivo) return;

        // Guardamos la posición actual del jugador activo
        Vector3 posicionActual = jugadorActivo.transform.position;

        // Obtenemos los colliders de ambos personajes
        Collider2D colActual = jugadorActivo.GetComponent<Collider2D>();
        Collider2D colNuevo = nuevoJugador.GetComponent<Collider2D>();

        float diferenciaAltura = 0f;

        // Si ambos tienen Collider2D, calculamos la diferencia de altura
        if (colActual != null && colNuevo != null)
        {
            diferenciaAltura = (colNuevo.bounds.extents.y - colActual.bounds.extents.y);
            Debug.Log($"[Cambio] Altura vieja: {colActual.bounds.extents.y:F2}, nueva: {colNuevo.bounds.extents.y:F2}, diferencia: {diferenciaAltura:F2}");
        }
        else
        {
            Debug.LogWarning("[Aviso] Uno de los personajes no tiene Collider2D asignado correctamente.");
        }

        // Calculamos la nueva posición del personaje entrante
        // Mantiene la posición X y Z, pero ajusta la Y según la diferencia de altura y el offset
        Vector3 nuevaPosicion = new Vector3(
            posicionActual.x,
            posicionActual.y + diferenciaAltura + offsetY,
            posicionActual.z
        );

        // Desactivamos el jugador anterior y activamos el nuevo
        jugadorActivo.SetActive(false);
        nuevoJugador.SetActive(true);

        // Movemos al nuevo jugador a la posición calculada
        nuevoJugador.transform.position = nuevaPosicion;

        // Actualizamos la referencia del jugador activo
        jugadorActivo = nuevoJugador;

        // Actualizamos la cámara para que siga al nuevo jugador
        if (camaraCinemachine != null)
            camaraCinemachine.Follow = jugadorActivo.transform;

        // Actualizamos el HUD para mostrar quién está activo
        ActualizarUI(jugadorActivo);

        Debug.Log($"[Cambio completado] Jugador activo: {jugadorActivo.name}, posición final: {jugadorActivo.transform.position}");
    }

    // --- MÉTODO PARA ACTIVAR SOLO UN PERSONAJE ---
    // Desactiva los demás jugadores y actualiza la cámara
    void ActivarSolo(GameObject objetivo)
    {
        player1.SetActive(objetivo == player1);
        player2.SetActive(objetivo == player2);
        player3.SetActive(objetivo == player3);

        if (camaraCinemachine != null)
            camaraCinemachine.Follow = objetivo.transform;
    }

    // --- MÉTODO PARA ACTUALIZAR EL HUD ---
    // Cambia el color del ícono del jugador activo
    void ActualizarUI(GameObject activo)
    {
        imgPlayer1.color = (activo == player1) ? Color.white : Color.gray;
        imgPlayer2.color = (activo == player2) ? Color.white : Color.gray;
        imgPlayer3.color = (activo == player3) ? Color.white : Color.gray;
    }
}
