
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Player Data")]
    [SerializeField] private PlayerStats stats;

    [Header("Ground Detection")]
    [SerializeField] private LayerMask groundLayer;

    [Header("Animation")]
    [SerializeField] private Animator bunnyAnimator;

    [Header("Sound Effects")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip jumpSound;

    [Header("Particle Effects")]
    [SerializeField] private GameObject landingDustPrefab;

    private Rigidbody2D rb;
    private Collider2D playerCollider;
    private float moveInput;
    private bool jumpRequested;
    private bool wasGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();

        if (bunnyAnimator == null)
        {
            bunnyAnimator = GetComponentInChildren<Animator>();
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (stats == null)
        {
            Debug.LogError("PlayerStats is missing!", this);
            enabled = false;
        }
    }

    void Start()
    {
        // Remember the initial ground state
        wasGrounded =
            playerCollider.IsTouchingLayers(groundLayer);
    }

    void Update()
    {
        moveInput = 0f;

        // Keyboard movement
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed ||
                Keyboard.current.leftArrowKey.isPressed)
            {
                moveInput = -1f;
            }

            if (Keyboard.current.dKey.isPressed ||
                Keyboard.current.rightArrowKey.isPressed)
            {
                moveInput = 1f;
            }

            // Keyboard jump
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                jumpRequested = true;
            }
        }

        // Mobile joystick and jump
        if (Gamepad.current != null)
        {
            float joystickX =
                Gamepad.current.leftStick.ReadValue().x;

            if (Mathf.Abs(joystickX) > 0.1f)
            {
                moveInput = joystickX;
            }

            if (Gamepad.current.buttonSouth.wasPressedThisFrame)
            {
                jumpRequested = true;
            }
        }
    }

    void FixedUpdate()
    {
        // Horizontal movement
        rb.linearVelocity = new Vector2(
            moveInput * stats.moveSpeed,
            rb.linearVelocity.y
        );

        // Check whether player touches ground
        bool isGrounded =
            playerCollider.IsTouchingLayers(groundLayer);

        // Detect landing: player was in the air and touches ground
        if (isGrounded && !wasGrounded &&
            rb.linearVelocity.y <= 0f)
        {
            SpawnLandingDust();
        }

        // Jump only when grounded
        if (jumpRequested && isGrounded)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                stats.jumpForce
            );

            // Play jump sound
            if (audioSource != null && jumpSound != null)
            {
                audioSource.PlayOneShot(jumpSound);
            }

            // Start jump animation immediately
            isGrounded = false;
        }

        // Update animation
        if (bunnyAnimator != null)
        {
            bunnyAnimator.SetBool("IsGrounded", isGrounded);
        }

        wasGrounded = isGrounded;
        jumpRequested = false;
    }

    void SpawnLandingDust()
    {
        if (landingDustPrefab == null)
            return;

        // Position particles at the player's feet
        Vector3 spawnPosition = new Vector3(
            transform.position.x,
            playerCollider.bounds.min.y,
            transform.position.z
        );

        GameObject particles = Instantiate(
            landingDustPrefab,
            spawnPosition,
            Quaternion.identity
        );

        Destroy(particles, 2f);
    }
}
