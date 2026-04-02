/*
 * EnemyStats
 * Назначение: совместимый адаптер над EnemyBase для систем, ожидающих EnemyStats.
 * Что делает: проксирует характеристики/урон/смерть и ретранслирует событие OnDied.
 * Связи: используется EnemyDeathRewarder и другими подсистемами, где ожидается EnemyStats.
 * Паттерны: Adapter, Facade.
 */

using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Адаптер к EnemyBase для совместимости с системами наград/подписок.
/// Источник истины по здоровью/смерти находится в EnemyBase.
/// </summary>
public class EnemyStats : MonoBehaviour
{
    // ... существующий код ...

    [Header("Спрайты врага")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite damagedSprite;
    [SerializeField] private float damageSpriteDuration = 0.2f;

    public Action<EnemyStats> OnDied { get; internal set; }
    public float ExperienceReward { get; internal set; }

    // ... существующий код ...

    public void TakeDamage(float amount)
    {
        // ... логика урона ...

        if (spriteRenderer != null && damagedSprite != null)
            StartCoroutine(ShowDamagedSprite());
    }

    internal void Setup(EnemyData enemyData)
    {
        throw new NotImplementedException();
    }

    private IEnumerator ShowDamagedSprite()
    {
        spriteRenderer.sprite = damagedSprite;
        yield return new WaitForSeconds(damageSpriteDuration);
        spriteRenderer.sprite = normalSprite;
    }
}
