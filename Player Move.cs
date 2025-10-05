using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float speed; // Speed of the player
    [SerializeField] private float jumpForce; // Jump force of the player
    [SerializeField] private float jumpHeight; // Jump height for controller input

    private float horizontal; // Horizontal input

    public Rigidbody2D rb; // Rigidbody2D component

    [SerializeField] private bool isJump; // Boolean to check if the player is jumping

    PlayerControls controls; // PlayerControlls component


    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // Get the Rigidbody2D component
    }
    void Update()
    {
        horizontal = Input.GetAxis("Horizontal"); // Get horizontal input
        rb.linearVelocity = new Vector2(speed * horizontal, rb.linearVelocity.y); // Set the x-velocity of the player
                                                                                  // Use a standard `if` statement to handle multiple boolean conditions.
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && !isJump)
        {
            if (rb.gravityScale == 1)
            {
                rb.AddForce(Vector2.up * jumpForce); // Add jump force to the player
            }
        }

        if (rb.gravityScale == -1)
        {
            jumpForce *= -1;
            if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && !isJump)
            {
                rb.AddForce(Vector2.down * jumpForce); // Add jump force to the player
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground")) // Check if the player is colliding with the ground
        {
            jumpForce = 325f; // Reset jump force to positive value
            isJump = false; // Set isJump to false, so the player can jump again
        }
        if (rb.gravityScale == -1)
        {
            isJump = false; // Set isJump to false, so the player can jump again
        }
    }
    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground")) // Check if the player is not colliding with the ground
        {
            isJump = true; // Set isJump to true, so the player cannot jump again
        }
        if (other.gameObject.CompareTag("Top") && rb.gravityScale == -1)
        {
            isJump = true; // Set isJump to true, so the player cannot jump again
        }
    }

    private void Awake()
    {
        
        controls = new PlayerControls(); // Initialize the PlayerControlls component
        controls.GamePlay.GAMEPADMOVE.performed += ctx => move(); // Set horizontal to -1 when MoveLeft is performed
        controls.GamePlay.PS4MOVE.performed += ctx => move(); // Set horizontal to -1 when MoveLeft is performed
        controls.GamePlay.GAMEPADJUMP.performed += ctx => jump();
        controls.GamePlay.GAMEPADJUMP1.performed += ctx => jump();
        controls.GamePlay.PS4JUMP.performed += ctx => Controllerjump();
        controls.GamePlay.PS4JUMP1.performed += ctx => Controllerjump();
    }

    private void move()
    {
        rb.linearVelocity = new Vector2(speed * horizontal, rb.linearVelocity.y);
    }

    private void jump()
    {
        if (rb.gravityScale == 1 && !isJump)
        {
            rb.AddForce(Vector2.up * jumpForce); // Add jump force to the player
        }

        if (rb.gravityScale == -1 && !isJump)
        {
            jumpForce *= -1;
            rb.AddForce(Vector2.down * jumpForce); // Add -jump force to the player
        }
    }
    private void Controllerjump()
    {
        if (rb.gravityScale == 1 && !isJump)
        {
            rb.AddForce(Vector2.up * jumpHeight); // Add jump force to the player
        }

        if (rb.gravityScale == -1 && !isJump)
        {
            jumpForce *= -1;
            rb.AddForce(Vector2.down * jumpHeight); // Add -jump force to the player
        }
    }
    private void OnEnable()
    {
        controls.GamePlay.Enable(); // Enable the PlayerControlls component
    }
    private void OnDisable()
    {
       controls.GamePlay.Disable(); // Disable the PlayerControlls component
    }
}
