using UnityEngine;

public class DoctorController : MonoBehaviour
{
    // --- Referencias ---
    private Rigidbody2D rb2D;
    private Animator anim;

    [Header("Movimiento")]
    public float moveSpeed = 5f;
    private float horizontalInput;

    [Header("Salto")]
    public float jumpForce = 7f;
    public Transform groundCheck;         // punto debajo del personaje
    public float groundCheckRadius = 0.1f; // radio del círculo para detectar el suelo
    public LayerMask groundLayer;         // capa del suelo
    private bool isGrounded = false;

    // --- Dirección ---
    private int facingDirection = 1;

    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // --- Movimiento lateral ---
        horizontalInput = Input.GetAxis("Horizontal");

        if (horizontalInput > 0)
        {
            facingDirection = 1;
            transform.rotation = Quaternion.Euler(0, 0, 0);
            anim.SetBool("caminar", true);
        }
        else if (horizontalInput < 0)
        {
            facingDirection = -1;
            transform.rotation = Quaternion.Euler(0, 180, 0);
            anim.SetBool("caminar", true);
        }
        else
        {
            anim.SetBool("caminar", false);
        }

        // --- Saltar ---
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, jumpForce);
            anim.SetBool("saltar", true);
        }
    }

    void FixedUpdate()
    {
        // --- Movimiento físico ---
        rb2D.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb2D.linearVelocity.y);

        // --- Comprobar si está en el suelo ---
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // --- Actualizar animación de salto ---
        if (isGrounded)
            anim.SetBool("saltar", false);
        else
            anim.SetBool("saltar", true);
    }

    // --- Visualizar el GroundCheck en el editor ---
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
