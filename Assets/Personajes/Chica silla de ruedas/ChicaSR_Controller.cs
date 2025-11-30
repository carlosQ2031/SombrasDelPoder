using UnityEngine;
using UnityEngine.Tilemaps;

public class ChicaSR_Controller : MonoBehaviour
{
    public Tilemap tilemap;

    private Rigidbody2D rb2D;
    private float horizontalInput;

    public float moveSpeed = 5f;
    public float dashSpeed = 15f;
    public float dashDuration = 0.3f;

    private float currentSpeed;

    public Animator anim;
    private bool isDashing = false;
    private float dashEndTime;
    private int facingDirection = 1;

    private Health health;

    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        currentSpeed = moveSpeed;
    }

    void Update()
    {
        Vector3Int cell = tilemap.WorldToCell(transform.position);

        if (RockSpawner.posicionesRoca.Contains(cell))
        {
            currentSpeed = moveSpeed * 0.5f;
        }
        else
        {
            currentSpeed = moveSpeed;
        }

        horizontalInput = Input.GetAxis("Horizontal");

        if (!isDashing)
        {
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
        }

        if (Input.GetKeyDown(KeyCode.Space) && !isDashing)
        {
            isDashing = true;
            dashEndTime = Time.time + dashDuration;
            anim.SetBool("dash", true);
            rb2D.linearVelocity = new Vector2(facingDirection * dashSpeed, 0);
        }

        if (isDashing && Time.time >= dashEndTime)
        {
            isDashing = false;
            anim.SetBool("dash", false);
            rb2D.linearVelocity = Vector2.zero;
        }
    }

    void FixedUpdate()
    {
        if (!isDashing)
        {
            rb2D.linearVelocity = new Vector2(horizontalInput * currentSpeed, rb2D.linearVelocity.y);
        }
    }

    public void RecibirDanio(int cantidad)
    {
        health.TakeDamage(cantidad);
    }
}
