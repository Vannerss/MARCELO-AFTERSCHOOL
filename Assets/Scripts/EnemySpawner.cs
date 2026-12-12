using UnityEngine;
using System.Collections.Generic;

// Spawns enemies in a ring around the player.
public class EnemySpawner : MonoBehaviour
{
    [Header("Target")]
    public Transform center;
    public string centerTag = "Player";

    [Header("Enemies")]
    public GameObject[] enemyPrefabs;

    [Header("Spawn Pattern")]
    public int amountPerWave = 6;
    public float spawnRadius = 10f;
    public float radiusVariation = 1f;
    public bool evenlySpaced = true;

    [Header("Timing")]
    public bool spawnOnStart = true;
    public bool repeat = true;
    public float timeBetweenWaves = 10f;

    [Header("Limits")]
    public int maxAlive = 30;

    private float nextWaveTime;
    private List<GameObject> alive = new List<GameObject>();

    void Start()
    {
        GameManager.instance.OnLevelPassed += OnLevelPassed;

        if (center == null)
        {
            var found = GameObject.FindGameObjectWithTag(centerTag);
            if (found != null) center = found.transform;
        }

        if (spawnOnStart) SpawnWave();
        nextWaveTime = Time.time + timeBetweenWaves;
    }

    private void OnLevelPassed()
    {
        foreach (var obj in alive) 
        {
            Destroy(obj.gameObject);
        }

        amountPerWave = 24;
        SpawnWave();
    }

    void Update()
    {
        alive.RemoveAll(e => e == null);

        if (!repeat) return;
        if (Time.time < nextWaveTime) return;

        SpawnWave();
        nextWaveTime = Time.time + timeBetweenWaves;
    }

    public void SpawnWave()
    {
        if (center == null || enemyPrefabs.Length == 0) return;

        for (int i = 0; i < amountPerWave; i++)
        {
            if (alive.Count >= maxAlive) return;

            float angle = evenlySpaced
                ? (360f / amountPerWave) * i
                : Random.Range(0f, 360f);

            SpawnAt(angle);
        }
    }

    void SpawnAt(float angleDegrees)
    {
        float radius = spawnRadius + Random.Range(-radiusVariation, radiusVariation);
        float rad = angleDegrees * Mathf.Deg2Rad;

        Vector2 offset = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * radius;
        Vector3 position = center.position + (Vector3)offset;

        GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        GameObject enemy = Instantiate(prefab, position, Quaternion.identity);
        alive.Add(enemy);
    }

    void OnDrawGizmosSelected()
    {
        Vector3 origin = center != null ? center.position : transform.position;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(origin, spawnRadius);
    }
}
