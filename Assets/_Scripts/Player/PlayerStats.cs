using System;
using UnityEngine;

/// <summary>
/// Отвечает за текущие характеристики игрока:
/// здоровье, мана/энергия, выносливость и связанные с ними события.
/// Хранит ТЕКУЩИЕ значения в рантайме и даёт методы для урона, лечения и управления выносливостью.
/// </summary>
public class PlayerStats : MonoBehaviour
{
    [Header("Данные игрока")]
    [Tooltip("ScriptableObject с базовыми параметрами игрока (PlayerData).")]
    public PlayerData playerData;

    [Header("Текущее состояние")]
    [SerializeField]
    [Tooltip("Текущее здоровье игрока.")]
    private float currentHealth;

    [SerializeField]
    [Tooltip("Текущая мана (или энергия) игрока.")]
    private float currentMana;

    [SerializeField]
    [Tooltip("Текущая выносливость игрока.")]
    private float currentStamina;

    /// <summary>
    /// Текущее здоровье игрока (только для чтения).
    /// Для изменения используйте методы TakeDamage() или Heal().
    /// </summary>
    public float CurrentHealth => currentHealth;

    /// <summary>
    /// Текущая мана игрока (только для чтения).
    /// Для изменения используйте метод AddMana().
    /// </summary>
    public float CurrentMana => currentMana;

    /// <summary>
    /// Текущая выносливость игрока (только для чтения).
    /// Для изменения используйте методы SpendStamina() или RecoverStamina().
    /// </summary>
    public float CurrentStamina => currentStamina;

    // События для связи с другими системами (UI, эффекты и т.п.)
    public event Action<float, float> OnHealthChanged;
    public event Action<float, float> OnManaChanged;
    public event Action<float, float> OnStaminaChanged;
    public event Action OnDeath;

    private void Awake()
    {
        InitializeFromData();
    }

    /// <summary>
    /// Инициализирует текущие значения из PlayerData.
    /// Можно вызвать повторно, например, при респауне.
    /// </summary>
    public void InitializeFromData()
    {
        if (playerData == null)
        {
            Debug.LogError("PlayerStats: PlayerData не назначен!", this);
            return;
        }

        currentHealth = Mathf.Clamp(playerData.maxHealth, 1f, float.MaxValue);
        currentMana = Mathf.Clamp(playerData.maxMana, 0f, float.MaxValue);
        currentStamina = Mathf.Clamp(playerData.maxStamina, 0f, float.MaxValue);

        OnHealthChanged?.Invoke(currentHealth, playerData.maxHealth);
        OnManaChanged?.Invoke(currentMana, playerData.maxMana);
        OnStaminaChanged?.Invoke(currentStamina, playerData.maxStamina);
    }

    /// <summary>
    /// Расходует выносливость игрока.
    /// </summary>
    public void SpendStamina(float amount)
    {
        if (amount <= 0f || currentStamina <= 0f)
            return;

        currentStamina -= amount;
        currentStamina = Mathf.Clamp(currentStamina, 0f, playerData.maxStamina);

        OnStaminaChanged?.Invoke(currentStamina, playerData.maxStamina);
    }

    /// <summary>
    /// Восстанавливает выносливость игрока.
    /// </summary>
    public void RecoverStamina(float amount)
    {
        if (amount <= 0f || currentStamina >= playerData.maxStamina)
            return;

        currentStamina += amount;
        currentStamina = Mathf.Clamp(currentStamina, 0f, playerData.maxStamina);

        OnStaminaChanged?.Invoke(currentStamina, playerData.maxStamina);
    }

    private void Update()
    {
        // Автоматическое восстановление выносливости
        if (currentStamina < playerData.maxStamina)
        {
            RecoverStamina(playerData.staminaRecoveryRate * Time.deltaTime);
        }
    }

    /// <summary>
    /// Проверяет, достаточно ли выносливости для действия.
    /// </summary>
    public bool HasEnoughStamina(float amount)
    {
        return currentStamina >= amount;
    }

    internal void ApplyLevelUpBonuses(float v1, float v2)
    {
        throw new NotImplementedException();
    }
}