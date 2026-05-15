using UnityEngine;

[System.Serializable]
public class EnemySpawnRate
{
    public GameObject enemyPrefab;
    [Range(0f, 100f)] 
    public float spawnChance; 
}

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Zones")]
    public Collider2D[] safeSpawnAreas;

    [Header("Phase 1: First 20 Seconds")]
    public EnemySpawnRate[] phase1Enemies; 

    [Header("Phase 2: After 20 Seconds")]
    public EnemySpawnRate[] phase2Enemies;

    [Header("Spawn Settings")]
    public float spawnDelay = 2f; 
    public float phase2UnlockTime = 20f; 
    
    // MỚI: Tách làm 2 biến để tạo "vùng cấm đẻ" quanh người chơi
    public float minSpawnRadius = 5f;  
    public float maxSpawnRadius = 15f; 

    private float spawnTimer = 0f;
    private float gameTimer = 0f;
    private Transform playerTarget;

    private void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) playerTarget = p.transform;
    }

    private void Update()
    {
        gameTimer += Time.deltaTime;
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnDelay)
        {
            SpawnEnemy();
            spawnTimer = 0f; 
        }
    }

    private void SpawnEnemy()
    {
        if (playerTarget == null) return; 

        EnemySpawnRate[] currentList = (gameTimer < phase2UnlockTime) ? phase1Enemies : phase2Enemies;
        GameObject prefabToSpawn = GetRandomEnemy(currentList);

        if (prefabToSpawn != null && safeSpawnAreas.Length > 0)
        {
            Collider2D randomZone = safeSpawnAreas[Random.Range(0, safeSpawnAreas.Length)];
            Bounds bounds = randomZone.bounds;

            // MỚI: Chọn khoảng cách an toàn (từ min đến max)
            float offset = Random.Range(minSpawnRadius, maxSpawnRadius);
            
            // 50% cơ hội quái sẽ đẻ bên TRÁI hoặc bên PHẢI người chơi
            if (Random.value > 0.5f) offset = -offset; 

            float randomX = playerTarget.position.x + offset;
            float randomY = playerTarget.position.y + Random.Range(-maxSpawnRadius, maxSpawnRadius);

            randomX = Mathf.Clamp(randomX, bounds.min.x, bounds.max.x);
            randomY = Mathf.Clamp(randomY, bounds.min.y, bounds.max.y);

            Vector2 spawnPos = new Vector2(randomX, randomY);
            Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
        }
    }

    private GameObject GetRandomEnemy(EnemySpawnRate[] enemyList)
    {
        float totalWeight = 0f;
        foreach (var enemy in enemyList) totalWeight += enemy.spawnChance;

        float randomValue = Random.Range(0f, totalWeight);
        float cumulativeWeight = 0f;

        foreach (var enemy in enemyList)
        {
            cumulativeWeight += enemy.spawnChance;
            if (randomValue <= cumulativeWeight) return enemy.enemyPrefab;
        }

        return null;
    }
}