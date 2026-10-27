using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 8.0f;
    public float jumpForce = 7.0f;

    [Header("Check if player is on the Ground")]
    public bool isGrounded = true;

    private Rigidbody playerRb;
    private Animator anim;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        // Inputs for vertical and horizontal movement
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        // Movement
        Vector3 movement = new Vector3(horizontalInput, 0, verticalInput).normalized;

        // Player movement per frame
        transform.Translate(movement * moveSpeed * Time.deltaTime, Space.World);

        // Rotates the player towards movement direction
        if (movement != Vector3.zero)
        {
            Quaternion toRotation = Quaternion.LookRotation(movement, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, 720 * Time.deltaTime);
        }

        // Spacebar = Jump, if player is on the ground
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }

        // Calculate player's current movement speed
        float currentSpeed = movement.magnitude * moveSpeed;

        // Dynamically changes the speed value for the player animations
        if (anim != null)
        {
            anim.SetFloat("Speed", currentSpeed);
        }

        if (anim == null)
        {
            Debug.LogError("Animator NOT found on Player or any child objects!");
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Reset jump ability when touching Ground
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}