using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private KeyboardGenerator keyboardGenerator;
    [SerializeField] private Transform enemiesContainer;

    [Header("Spawn Settings")]
    [SerializeField] private float initialSpawnInterval = 2f;
    [SerializeField] private float minimumSpawnInterval = 0.4f;
    [SerializeField] private float difficultyIncrease = 0.015f;
    [SerializeField] private int maxEnemies = 100;

    [Header("Arena Settings")]
    [SerializeField] private float spawnRangeX = 7.5f;
    [SerializeField] private float spawnRangeZ = 4f;
    [SerializeField] private float spawnHeight = 0.8f;

    private readonly List<GameObject> activeEnemies = new();

    private float spawnTimer;
    private float elapsedTime;
    private bool canSpawn = true;

    public int EnemyCount => activeEnemies.Count;

    public IReadOnlyList<GameObject> ActiveEnemies => activeEnemies;

    private void Start ()
    {
        if ( enemyPrefab == null || keyboardGenerator == null )
        {
            Debug.LogError("Enemy Spawner references are missing.", this);

            enabled = false;
            return;
        }

        spawnTimer = initialSpawnInterval;
    }

    private void Update ()
    {
        RemoveDestroyedEnemies();

        if ( ! canSpawn ) return;

        elapsedTime += Time.deltaTime;
        spawnTimer -= Time.deltaTime;

        if ( spawnTimer <= 0f )
        {
            if ( activeEnemies.Count < maxEnemies )
                SpawnEnemy();

            spawnTimer = GetSpawnInterval();
        }
    }

    private float GetSpawnInterval ()
    {
        float interval = initialSpawnInterval - elapsedTime * difficultyIncrease;

        return Mathf.Max(minimumSpawnInterval, interval);
    }

    private void SpawnEnemy ()
    {
        Vector3 spawnPosition = GetRandomSpawnPosition();

        GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity, enemiesContainer);

        if ( ! enemy.TryGetComponent(out EnemyMovement movement) )
        {
            Debug.LogError("EnemyMovement is missing.", enemy);
            Destroy(enemy);
            return;
        }

        movement.Initialize(keyboardGenerator);

        activeEnemies.Add(enemy);
    }

    private Vector3 GetRandomSpawnPosition ()
    {
        int side = Random.Range(0, 4);

        Vector3 position;

        switch (side)
        {
            case 0:
                position = new Vector3(-spawnRangeX, spawnHeight, Random.Range(-spawnRangeZ, spawnRangeZ));
                break;
            case 1:
                position = new Vector3(spawnRangeX, spawnHeight, Random.Range(-spawnRangeZ, spawnRangeZ));
                break;
            case 2:
                position = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), spawnHeight, spawnRangeZ);
                break;

            default:
                position = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), spawnHeight, -spawnRangeZ);
                break;
        }

        return transform.TransformPoint(position);
    }

    private void RemoveDestroyedEnemies ()
    {
        activeEnemies.RemoveAll(enemy => enemy == null);
    }

    public void SetSpawning ( bool value )
    {
        canSpawn = value;
    }
}
