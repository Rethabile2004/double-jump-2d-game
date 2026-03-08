using UnityEngine;

// Student Number: 222052986
// Mechanic: Player can move left/right and perform a double jump.

// click a/ left keyboard arrow to move to the left or
// d/ right keyboard arrow to move to the right.
// click spacebar to jump and double jump.

public class PlayerController : MonoBehaviour
{
    // Movement speed
    public float moveSpeed = 5f;

    // Jump force
    public float jumpForce = 8f;

    // Maximum number of jumps allowed
    public int maxJumps = 2;

    private int jumpCount;

    private Rigidbody2D rb;

    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        jumpCount = 0;
    }

    void Update()
    {
        MovePlayer();
        Jump();
    }

    void MovePlayer()
    {
        float move = Input.GetAxis("Horizontal");

        rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);
    }

    void Jump()
    {
        if (Input.GetButtonDown("Jump") && jumpCount < maxJumps)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);

            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

            jumpCount++;
        } // ensures that the player can only jump twice
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpCount = 0;
        }
    } // Resets jump count upon landing on ground-tagged platform.
}