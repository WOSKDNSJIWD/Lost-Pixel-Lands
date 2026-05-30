using System;
using UnityEngine;

/// <summary>
/// ќтвечает за характеристики игрока:
/// здоровье, мана, выносливость, урон, лечение и смерть.
/// </summary>
public class PlayerStats : MonoBehaviour, IDamageable
{
    [Header("ƒанные игрока")]
    [Tooltip("ScriptableObject с базовыми параметрами игрока.")]
    public PlayerData playerData;

    [Header("“екущее состо€ние")]
    [SerializeField]
    private float currentHealth;

    [SerializeField]
    private float currentMana;

    [SerializeField]
    private float currentStamina;

    private bool isDead;

    // =========================
    // PROPERTIES
    // =========================

    public float CurrentHealth => currentHealth;
    public float CurrentMana => currentMana;
    public float CurrentStamina => currentStamina;
    public bool IsDead => isDead;

    // =========================
    // EVENTS
    // =========================

    public event Action<float, float> OnHealthChanged;
    public event Action<float, float> OnManaChanged;
    public event Action<float, float> OnStaminaChanged;
    public event Action OnDeath;

    // =========================
    // UNITY
    // =========================

    private void Awake()
    {
        InitializeFromData();
    }

    private void Update()
    {
        // јвтовосстановление выносливости
        if (currentStamina < playerData.maxStamina)
        {
            RecoverStamina(playerData.staminaRecoveryRate * Time.deltaTime);
        }
    }

    // =========================
    // INITIALIZATION
    // =========================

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

        isDead = false;

        OnHealthChanged?.Invoke(currentHealth, playerData.maxHealth);
        OnManaChanged?.Invoke(currentMana, playerData.maxMana);
        OnStaminaChanged?.Invoke(currentStamina, playerData.maxStamina);
    }

    // =========================
    // HEALTH
    // =========================

    public void TakeDamage(float amount)
    {
        if (playerData == null)
        {
            Debug.LogWarning("PlayerData не назначен.", this);
            return;
        }

        if (amount <= 0f || isDead)
            return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, playerData.maxHealth);

        OnHealthChanged?.Invoke(currentHealth, playerData.maxHealth);

        if (currentHealth <= 0f)
        {
            isDead = true;

            Debug.Log($"{name}: игрок умер.");

            OnDeath?.Invoke();
        }
    }

    public void Heal(float amount)
    {
        if (playerData == null)
        {
            Debug.LogWarning("PlayerData не назначен.", this);
            return;
        }

        if (amount <= 0f || isDead)
            return;

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, playerData.maxHealth);

        OnHealthChanged?.Invoke(currentHealth, playerData.maxHealth);
    }

    // =========================
    // MANA
    // =========================

    public void AddMana(float amount)
    {
        if (playerData == null)
        {
            Debug.LogWarning("PlayerData не назначен.", this);
            return;
        }

        if (Mathf.Approximately(amount, 0f))
            return;

        currentMana += amount;
        currentMana = Mathf.Clamp(currentMana, 0f, playerData.maxMana);

        OnManaChanged?.Invoke(currentMana, playerData.maxMana);
    }

    // =========================
    // STAMINA
    // =========================

    public bool HasEnoughStamina(float amount)
    {
        return currentStamina >= amount;
    }

    public void SpendStamina(float amount)
    {
        if (amount <= 0f || currentStamina <= 0f)
            return;

        currentStamina -= amount;

        currentStamina = Mathf.Clamp(
            currentStamina,
            0f,
            playerData.maxStamina
        );

        OnStaminaChanged?.Invoke(
            currentStamina,
            playerData.maxStamina
        );
    }

    public void RecoverStamina(float amount)
    {
        if (amount <= 0f ||
            currentStamina >= playerData.maxStamina)
            return;

        currentStamina += amount;

        currentStamina = Mathf.Clamp(
            currentStamina,
            0f,
            playerData.maxStamina
        );

        OnStaminaChanged?.Invoke(
            currentStamina,
            playerData.maxStamina
        );
    }

    // =========================
    // LEVEL UP
    // =========================

    public void ApplyLevelUpBonuses(
        float healthBonus,
        float manaBonus
    )
    {
        if (playerData == null)
        {
            Debug.LogWarning("PlayerData не назначен.", this);
            return;
        }

        playerData.maxHealth += healthBonus;
        playerData.maxMana += manaBonus;

        currentHealth = playerData.maxHealth;

        currentMana = Mathf.Clamp(
            currentMana,
            0f,
            playerData.maxMana
        );

        OnHealthChanged?.Invoke(
            currentHealth,
            playerData.maxHealth
        );

        OnManaChanged?.Invoke(
            currentMana,
            playerData.maxMana
        );
    }
    private void Start()
    {
        PlayerStats playerStats = GetComponent<PlayerStats>();
        if (playerStats != null)
        {
            playerStats.OnDeath += HandlePlayerDeath;
        }
    }

    private void HandlePlayerDeath()
    {
        Debug.Log("»грок умер. ѕерезапуск уровн€...");
        // «десь можно вызвать метод дл€ перезапуска уровн€
        // Ќапример: SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}