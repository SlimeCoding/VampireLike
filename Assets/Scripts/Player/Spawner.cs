using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    public Transform spawnParent;       
    public GameObject enemyPrefab;

    [Header("Spawn Settings")]
    public float spawnInterval = 5f;
    public int minSpawnCount = 1;
    public int maxSpawnCount = 5;

    private float timer;
    private Transform[] spawnPoints;

    void Start()
    {
        // јвтоматически собираем все дочерние точки
        spawnPoints = spawnParent.GetComponentsInChildren<Transform>();

        // ѕервый элемент Ч сам родитель, его убираем
        List<Transform> points = new List<Transform>(spawnPoints);
        points.Remove(spawnParent);
        spawnPoints = points.ToArray();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemies();
            RotateSpawnParent();
            timer = 0f;
        }
    }

    void SpawnEnemies()
    {
        int spawnCount = Random.Range(minSpawnCount, maxSpawnCount + 1);

        // —оздаЄм список доступных точек
        List<Transform> availablePoints = new List<Transform>(spawnPoints);

        for (int i = 0; i < spawnCount; i++)
        {
            if (availablePoints.Count == 0)
                break;

            int randomIndex = Random.Range(0, availablePoints.Count);
            Transform chosenPoint = availablePoints[randomIndex];

            Instantiate(enemyPrefab, chosenPoint.position, Quaternion.identity);

            // ”дал€ем точку, чтобы она не использовалась повторно
            availablePoints.RemoveAt(randomIndex);
        }
    }

    void RotateSpawnParent()
    {
        float randomY = Random.Range(0f, 360f);
        spawnParent.rotation = Quaternion.Euler(0f, randomY, 0f);
    }
}
