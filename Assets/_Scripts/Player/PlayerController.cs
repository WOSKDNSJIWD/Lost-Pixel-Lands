using UnityEngine;

/// <summary>
/// Player movement controller for 2D.
/// Uses Rigidbody2D for physics-based movement and CapsuleCollider2D for collision.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Player stats component (health, move speed, jump force, etc.).")]
    [SerializeField] private PlayerStats playerStats;

    [Tooltip("Camera transform used as reference for movement (usually main camera or Cinemachine virtual camera).")]
    [SerializeField] private Transform cameraTransform;

    [Tooltip("Root transform of the visual model (rotates to face camera).")]
    [SerializeField] private Transform visualRoot;

    [Header("Movement & Physics")]
    [Tooltip("Gravity value (negative).")]
    [SerializeField] private float gravity = -9.81f;

    [Tooltip("Speed multiplier when sprinting.")]
    [SerializeField] private float sprintMultiplier = 1.5f;

    private Rigidbody2D rb2D;
    private CapsuleCollider2D capsuleCollider;
    private bool isGrounded;

    /// <summary>
    /// �������������� ������ �� Rigidbody2D, PlayerStats � ������.
    /// ���������� ���� ��� ��� �������� �������.
    /// </summary>
    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        capsuleCollider = GetComponent<CapsuleCollider2D>();

        if (playerStats == null)
            playerStats = GetComponent<PlayerStats>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        // ��������� Rigidbody2D
        rb2D.gravityScale = 0f;
        rb2D.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    /// <summary>
    /// ������� ������� ���� �����������.
    /// ������ ���� ������������ �������� � ������, ����� ���������� ����������� ����� ����� � InputManager.
    /// </summary>
    private void Update()
    {
        if (InputManager.Instance == null)
            return;

        HandleMovement();
        HandleJump();

        InputManager.Instance.ResetButtonFlags();
    }

    /// <summary>
    /// ������� �������� ������������ ������ � ������� Rigidbody2D.
    /// </summary>
    private void HandleMovement()
    {
        Vector2 moveInput = InputManager.Instance.MoveInput;
        Vector2 moveDirection = moveInput.normalized;

        float speed = 5f;

        if (playerStats != null && playerStats.playerData != null)
        {
            speed = playerStats.playerData.moveSpeed;
        }

        if (InputManager.Instance.IsSprintHeld())
        {
            speed *= sprintMultiplier;
        }

        // Движение в 2D-пространстве (top-down)
        Vector2 velocity = moveDirection * speed;

        // Применяем скорость к Rigidbody2D
        rb2D.linearVelocity = velocity;
    }

    /// <summary>
    /// ������������ ������: ���� ����� ����� �� ����� � ������ ������
    /// ���� ������ � ���� �����, ����� ������������ �������� �����.
    /// </summary>
    private void HandleJump()
    {
        isGrounded = CheckIfGrounded();

        if (isGrounded && InputManager.Instance.IsJumpPressed())
        {
            float jumpForce = 5f;

            if (playerStats != null && playerStats.playerData != null)
            {
                jumpForce = playerStats.playerData.jumpForce;
            }

            rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, jumpForce);
        }
    }

    /// <summary>
    /// ���������, ��������� �� ����� �� �����.
    /// </summary>
    private bool CheckIfGrounded()
    {
        // �������� ������� ����� ����� CapsuleCollider2D
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 0.1f, LayerMask.GetMask("Ground"));
        return hit.collider != null;
    }
}