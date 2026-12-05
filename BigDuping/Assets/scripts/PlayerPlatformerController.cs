using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPlatformerController : PhysicsObject
{
    public float jumpTakeOffSpeed = 12.0f;
    public float maxSpeed = 7.0f;
    public float fallForce = .5f;
    public float coyoteTime = .12f;
    public float jumpBufferTime = .15f;

    [Header("Checks (no longer used for jumping)")]
    [SerializeField] private Transform _groundCheckPoint;
    [SerializeField] private Vector2 _groundCheckSize = new Vector2(0.49f, 0.03f);

    [Header("Layers & Tags")]
    [SerializeField] private LayerMask _groundLayer;

    [Header("Audio")]
    [SerializeField] private AudioClip jumpSound;
    [SerializeField, Range(0f, 1f)] private float jumpVolume = 0.7f;

    private SpriteRenderer spriteRenderer;
    private PlayerInput playerInput;
    private Animator animator;
    private AudioSource audioSource;

    private float jumpBufferTimer;

    public bool IsJumping { get; private set; }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerInput = GetComponent<PlayerInput>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        animator.SetBool("grounded", grounded);
        animator.SetFloat("velocityX", Mathf.Abs(velocity.x) / maxSpeed);

        // Coyote time: refreshed while grounded, counts down in the air
        if (grounded)
            lastOnGroundTime = coyoteTime;
        else
            lastOnGroundTime -= Time.deltaTime;

        jumpBufferTimer -= Time.deltaTime;

        // Jump if a press is buffered and we're (recently) on the ground
        if (jumpBufferTimer > 0f && (grounded || lastOnGroundTime > 0f) && velocity.y <= 0.1f)
        {
            ReleaseMovingPlatform();
            velocity.y = jumpTakeOffSpeed;
            jumpBufferTimer = 0f;
            lastOnGroundTime = 0f;

            if (jumpSound != null && audioSource != null)
                audioSource.PlayOneShot(jumpSound, jumpVolume);
        }

        if (velocity.y < 0)
        {
            velocity.y -= fallForce;
        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            jumpBufferTimer = jumpBufferTime;   // remember the press
        }
        else if (context.canceled)
        {
            if (velocity.y > 0)
            {
                velocity.y += fallForce;
            }
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        Vector2 move = Vector2.zero;
        move.x = context.ReadValue<Vector2>().x;

        bool flipSprite = (spriteRenderer.flipX ? (move.x > 0.01f) : (move.x < -0.01f));
        if (flipSprite)
        {
            spriteRenderer.flipX = !spriteRenderer.flipX;
        }

        targetVelocity = move * maxSpeed;
    }
}