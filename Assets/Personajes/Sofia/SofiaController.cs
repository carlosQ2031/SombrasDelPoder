using UnityEngine;
using UnityEngine.Tilemaps;

public class SofiaController : MonoBehaviour
{
    public Tilemap tilemap;

    Rigidbody2D rb2D;
    float horizontalInput;

    public float moveSpeed = 5f;

    // salto
    public float jumpForce = 8f;
    public LayerMask groundLayer;
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;

    float currentSpeed;

    public Animator anim;
    int facingDirection = 1;

    // NUEVO: estado previo para debug
    bool isGrounded;
    bool lastGroundedState;

    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        currentSpeed = moveSpeed;
        lastGroundedState = true;
    }

    void Update()
    {
        // === DETECCIÓN DE SUELO ===
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        // Log solo si cambia el estado
        if (isGrounded != lastGroundedState)
        {
            if (isGrounded)
                Debug.Log("TOCANDO SUELO");
            else
                Debug.Log("EN EL AIRE");

            lastGroundedState = isGrounded;
        }

        // Celda del tilemap
        Vector3Int cell = tilemap.WorldToCell(transform.position);

        if (RockSpawner.posicionesRoca.Contains(cell))
            currentSpeed = moveSpeed * 0.5f;
        else
            currentSpeed = moveSpeed;

        // Movimiento horizontal
        horizontalInput = Input.GetAxis("Horizontal");

        // Dirección y caminar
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

        // Saltar
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, jumpForce);
        }

        // Control de animación saltar
        anim.SetBool("saltar", !isGrounded);

        // Atacar
        if (Input.GetKeyDown(KeyCode.F))
        {
            anim.SetBool("atacar", true);
        }
        else if (Input.GetKeyUp(KeyCode.F))
        {
            anim.SetBool("atacar", false);
        }
    }

    void FixedUpdate()
    {
        rb2D.linearVelocity =
            new Vector2(horizontalInput * currentSpeed, rb2D.linearVelocity.y);
    }
}
