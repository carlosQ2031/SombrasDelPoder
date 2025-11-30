using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MovementController : MonoBehaviour
{
    // Variables p�blicas (puedes ajustarlas en el Inspector de Unity)
    public float moveSpeed = 5f;
    public float jumpForce = 400f;

    // Referencias a otros componentes que el script necesita
    private Animator animator;
    private Rigidbody2D rb;

    private int librery;
    public TMP_Text TextLib;


    void Start()
    {
        // Obtener los componentes del objeto Sof1 al iniciar el juego
        // Esto es necesario para controlar las animaciones y la f�sica.
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // --- 1. Entrada y Movimiento ---
        float horizontalInput = Input.GetAxisRaw("Horizontal"); // Lee A/D o flechas
        bool isMoving = horizontalInput != 0;

        // Mover el personaje usando Rigidbody2D
        // Mantiene la velocidad vertical (rb.velocity.y)
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);

        // --- 2. Control de Animaci�n de Caminar ---
        // Activa/desactiva el par�metro Bool 'IsWalking' en el Animator
        if (animator != null)
        {
            animator.SetBool("IsWalking", isMoving);
        }

        // --- 3. Voltear el Personaje (Flip) ---
        // Voltea el sprite cambiando la escala X. Aseg�rate que 0.1 sea el valor correcto.
        if (horizontalInput > 0)
        {
            // Derecha (escala X positiva)
            transform.localScale = new Vector3(0.1f, 0.1f, 1f);
        }
        else if (horizontalInput < 0)
        {
            // Izquierda (escala X negativa para voltear)
            transform.localScale = new Vector3(-0.1f, 0.1f, 1f);
        }

        // --- 4. Salto (Tecla W) ---
        if (Input.GetKeyDown(KeyCode.W))
        {
            // Aplicar fuerza para saltar
            rb.AddForce(new Vector2(0f, jumpForce));

            // Activar el Trigger de animaci�n 'Jump'
            if (animator != null)
            {
                animator.SetTrigger("Jump");
            }
        }

        // --- 5. Ataque (Tecla Espacio) ---
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Activar el Trigger de animaci�n 'Attack'
            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Coin"))
        {
            Destroy(collision.gameObject);
            librery++;
            TextLib.text = librery.ToString();
        }


        if (collision.transform.CompareTag("Spikes"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        if (collision.transform.CompareTag("Librery"))
        {
            Vector2 knockbackDir = (rb.position-(Vector2)collision.transform.position).normalized;
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(knockbackDir * 3, ForceMode2D.Impulse);

            BoxCollider2D[] colliders = collision.gameObject.GetComponents<BoxCollider2D>();

            foreach ( BoxCollider2D col in colliders)
            {
                col.enabled = false;
            }

            collision.GetComponent<Animator>().enabled = true;
            Destroy(collision.gameObject, 0.5f);
        }
    }
}