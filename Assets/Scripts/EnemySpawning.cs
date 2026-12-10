using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawning : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    [Tooltip("Slot 0: Standard Cell (CancerCell), Slot 1: Receptor Cell (enemy2)")]
    [SerializeField] private GameObject[] enemyPrefabs;

    [Range(0f, 1f)]
    [Tooltip("Probability of spawning Enemy #2 (Receptor variant). e.g., 0.3 = 30%")]
    [SerializeField] private float receptorEnemyChance = 0.35f;

    Vector2 spawnPoint;

    [Header("Spawn Settings")]
    [SerializeField] float cooldown = 2f;
    float actualCooldown;
    [SerializeField] float spawnRate = 1f;
    float timer;
    bool timeToSpawn;
    [SerializeField] bool keepSpawning = false;

    [Header("Restrictions & Hierarchy")]
    [SerializeField] int maxEnemies = 10;
    [SerializeField] Transform enemyList;

    [Header("Boundaries & Edge Padding")]
    [SerializeField] Transform wallOne;
    [SerializeField] Transform wallTwo;
    [SerializeField] Transform topBoundary;
    [Tooltip("Inward margin from Left/Right walls for normal cells")]
    [SerializeField] float normalEdgePadding = 0.6f;
    [Tooltip("Extra inward margin so wide Receptor cells and their outer markers stay fully on screen")]
    [SerializeField] float receptorEdgePadding = 1.5f;

    void Start()
    {
        enemyList = GameObject.Find("EnemyList").transform;
        timeToSpawn = false;

        actualCooldown = cooldown / spawnRate;
        timer = 0;
    }

    public void StartSpawning()
    {
        keepSpawning = true;
        timeToSpawn = true;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        DetermineSpawning();

        if (timeToSpawn && keepSpawning)
        {
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0) return;

        // 1. Choose which enemy to spawn FIRST so we know how wide it is
        bool isReceptor = enemyPrefabs.Length > 1 && Random.value < receptorEnemyChance;
        GameObject selectedPrefab = isReceptor ? enemyPrefabs[1] : enemyPrefabs[0];

        // 2. Apply wider horizontal margin for the big receptor cell
        float padding = isReceptor ? receptorEdgePadding : normalEdgePadding;
        RandomizeSpawn(padding);

        Instantiate(selectedPrefab, spawnPoint, Quaternion.identity, enemyList);
        timeToSpawn = false;
    }

    void RandomizeSpawn(float edgePadding)
    {
        if (wallOne == null || wallTwo == null || topBoundary == null) return;

        float minX = Mathf.Min(wallOne.position.x, wallTwo.position.x) + edgePadding;
        float maxX = Mathf.Max(wallOne.position.x, wallTwo.position.x) - edgePadding;

        // Safety clamp in case padding is ever larger than half the screen width
        if (minX > maxX)
        {
            float centerX = (wallOne.position.x + wallTwo.position.x) * 0.5f;
            minX = maxX = centerX;
        }

        float spawnX = Random.Range(minX, maxX);
        spawnPoint = new Vector2(spawnX, topBoundary.position.y);
    }

    void DetermineSpawning()
    {
        timer += Time.deltaTime;

        if (enemyList != null && enemyList.childCount >= maxEnemies)
        {
            timeToSpawn = false;
        }
        else if (timer >= actualCooldown)
        {
            timeToSpawn = true;
            timer = 0;
        }
    }

    public void SetSpawning(bool val)
    {
        keepSpawning = val;
    }
}