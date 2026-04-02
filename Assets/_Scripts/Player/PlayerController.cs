using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerController2D : MonoBehaviour
{
    [Header("Параметры движения")]
    [SerializeField] private PlayerData playerData; // ссылка на ScriptableObject
    private float moveSpeed => playerData != null ? playerData.moveSpeed : 5f;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    // --- Новые поля для выносливости ---
    private float currentStamina;
    private float maxStamina => playerData != null ? playerData.maxStamina : 100f;
    private float staminaRecoveryRate => playerData != null ? playerData.staminaRecoveryRate : 5f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentStamina = maxStamina;
    }

    private void Update()
    {
        // Получаем ввод игрока (WASD или стрелки)
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        moveInput.Normalize(); // Нормализуем вектор, чтобы не было ускорения при диагональном движении

        // Восстановление выносливости
        if (currentStamina < maxStamina)
        {
            currentStamina += staminaRecoveryRate * Time.deltaTime;
            if (currentStamina > maxStamina)
                currentStamina = maxStamina;
        }
    }

    private void FixedUpdate()
    {
        // Двигаем игрока, используя Rigidbody2D для физики
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }
}