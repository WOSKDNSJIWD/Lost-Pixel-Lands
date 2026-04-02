/*
 * EnemyBase
 * Назначение: базовое поведение врага в runtime (цель, движение, атака, получение урона).
 * Что делает: хранит состояние здоровья экземпляра, преследует цель и выполняет простую атаку по кулдауну.
 * Связи: читает баланс из EnemyData, используется EnemySpawner и адаптером EnemyStats.
 * Паттерны: Single Responsibility (поведение врага), Data + Runtime State.
 */

using System;
using UnityEngine;

/// <summary>
/// Базовый класс поведения врага для simple-ветки.
/// </summary>
public class EnemyBase : MonoBehaviour
{
    [Header("Данные врага")]
    [SerializeField] private EnemyData enemyData;

    [Header("Состояние")]
    [SerializeField] private float currentHealth;

    [Header("Цель")]
    [SerializeField] private Transform target;

    [Header("Физика")]
    [SerializeField] private Rigidbody2D rb;

    [Header("Тайминги")]
    [Min(0f)][SerializeField] private float attackCooldown = 1f;

    private float nextAttackTime;
    private bool isDead;

    public EnemyData Data => enemyData;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => enemyData != null ? enemyData.maxHealth : 0f;
    public float MoveSpeed => enemyData != null ? enemyData.moveSpeed : 0f;
    public float Damage => enemyData != null ? enemyData.damage : 0f;
    public float AttackRange => enemyData != null ? enemyData.attackRange : 0f;
    public float DetectionRange => enemyData != null ? enemyData.detectionRange : 0f;
    public bool IsDead => isDead;

    public event Action OnDied;

    private void Awake()
    {
        if (enemyData != null)
            currentHealth = enemyData.maxHealth;

        if (rb == null)
            rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (isDead || target == null)
            return;

        float distanceToTarget = Vector2.Distance(transform.position, target.position);

        if (distanceToTarget <= AttackRange)
            TryAttack();
        else if (distanceToTarget <= DetectionRange)
            MoveTowardsTarget();
    }

    public void Setup(EnemyData data)
    {
        enemyData = data;
        currentHealth = enemyData != null ? enemyData.maxHealth : 0f;
        isDead = false;
        nextAttackTime = 0f;
    }

    public virtual void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0f, MaxHealth);

        Debug.Log($"{name}: получил {damage} урона. Здоровье: {currentHealth}/{MaxHealth}");

        if (currentHealth <= 0f)
            Die();
    }

    public virtual void Die()
    {
        if (isDead)
            return;

        isDead = true;
        OnDied?.Invoke();
        Destroy(gameObject);
    }

    private void MoveTowardsTarget()
    {
        Vector2 direction = (target.position - transform.position).normalized;
        rb.linearVelocity = direction * MoveSpeed;
    }

    private void TryAttack()
    {
        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;
        Attack();
    }

    public virtual void Attack()
    {
        Debug.Log($"{name} атакует {target.name} с уроном {Damage}");
    }
}
