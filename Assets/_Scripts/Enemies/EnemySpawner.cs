/*
 * EnemySpawner
 * Назначение: простой спавнер врагов для student/simple-ветки.
 * Что делает: создаёт врагов через Instantiate по точкам спавна и ограничивает число активных врагов.
 * Связи: использует EnemyData/EnemyBase; может быть запущен внешней encounter-системой.
 * Паттерны: Composition, Local Validation, Fail Fast.
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Простой спавнер для уроков без pooling/factory.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [Header("Точки спавна")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Типы врагов")]
    [SerializeField] private EnemyData[] enemyDataList;

    [Header("Настройки спавна")]
    [Min(0.1f)][SerializeField] private float spawnInterval = 5f;
    [Min(0)][SerializeField] private int maxEnemies = 10;
    [SerializeField] private bool spawnOnStart = true;

    private bool isSpawning;
    private Coroutine spawnCoroutine;
    private readonly List<EnemyBase> activeEnemies = new List<EnemyBase>();

    private void Start()
    {
        if (spawnOnStart)
            StartSpawning();
    }

    public void StartSpawning()
    {
        if (isSpawning)
            return;

        isSpawning = true;
        spawnCoroutine = StartCoroutine(SpawnCoroutine());
    }

    public void StopSpawning()
    {
        if (!isSpawning)
            return;

        isSpawning = false;
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
    }

    private IEnumerator SpawnCoroutine()
    {
        while (isSpawning)
        {
            yield return new WaitForSeconds(spawnInterval);

            if (activeEnemies.Count >= maxEnemies)
                continue;

            SpawnEnemy();
        }
    }

    public EnemyBase SpawnEnemy()
    {
        if (enemyDataList == null || enemyDataList.Length == 0)
            return null;

        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        EnemyData selectedData = enemyDataList[Random.Range(0, enemyDataList.Length)];

        GameObject enemyObject = Instantiate(selectedData.prefab, spawnPoint.position, Quaternion.identity);
        EnemyBase enemy = enemyObject.GetComponent<EnemyBase>();

        if (enemy != null)
        {
            enemy.Setup(selectedData);
            activeEnemies.Add(enemy);
        }

        return enemy;
    }
    private void Update()
    {
        if (InputManager.Instance == null)
            return;

        HandleMovement();
        HandleAttack();
    }

    private void HandleAttack()
    {
        throw new System.NotImplementedException();
    }

    private void HandleMovement()
    {
        throw new System.NotImplementedException();
    }
}