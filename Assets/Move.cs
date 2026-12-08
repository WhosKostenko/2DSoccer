
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    Rigidbody2D rb;
    PlayerInput pi;

    public float speed;
    public float jumpSpeed;

    float xMovementAmount;
    //float yMovementAmount;

    // Detect whether the player is touching the ground.
    bool onGround = false;

    void Start()
    {
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        rb = GetComponent<Rigidbody2D>();
        pi = GetComponent<PlayerInput>();
    }

    void Update()
    {
        // Access the Move input action.
        InputAction move = pi.actions["Move"];

        // Read movement input.
        Vector2 movementAmount = move.ReadValue<Vector2>();

        xMovementAmount = movementAmount.x * (speed * Time.deltaTime);
        /*yMovementAmount = movementAmount.y * (speed * Time.deltaTime);
        */
        // Move the player horizontally while preserving jump/fall velocity.
        rb.linearVelocity = new Vector2(movementAmount.x * speed, rb.linearVelocity.y);

        // Check whether movement input is being held.
        if (move.IsPressed() == true)
        {
            Vector2 position = transform.position;

            position.x = position.x + xMovementAmount;
            /*position.y = position.y + yMovementAmount;
            */
            transform.position = position;
        }
    }

    // Movement input callback.
    void OnMove()
    {
        Vector2 position = transform.position;

        position.x = position.x + xMovementAmount;
        /*position.y = position.y + yMovementAmount;
        */
        transform.position = position;
    }

    // Detect when the player touches the ground.
    void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject go = collision.gameObject;

        if (go.CompareTag("Ground"))
        {
            onGround = true;
        }
    }

    // Detect when the player leaves the ground.
    void OnCollisionExit2D(Collision2D collision)
    {
        GameObject go = collision.gameObject;

        if (go.CompareTag("Ground"))
        {
            onGround = false;
        }
    }

    // Jump when the player is on the ground.
    void OnJump()
    {
        if (onGround == true)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed);
        }
    }
}
