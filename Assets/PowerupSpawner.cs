using System.Collections;
using UnityEngine;

public class PowerupSpawner : MonoBehaviour
{
    public GameObject powerupPrefab;
    public Transform playerTransform;

    [Header("Spawn timing (seconds)")]
    public float minSpawnInterval = 15f;
    public float maxSpawnInterval = 30f;

    [Header("Spawn distance from player")]
    public float minDistance = 3f;
    public float maxDistance = 12f;

    public int maxActivePowerups = 2;
    public float powerupLifetime = 10f;

    private int activeCount = 0;

    private void Start()
    {
        if (playerTransform == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) playerTransform = p.transform;
        }

        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            float wait = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(wait);

            if (powerupPrefab == null || playerTransform == null) continue;
            if (activeCount >= maxActivePowerups) continue;

            Vector3 spawnPos = FindSpawnPositionNearPlayer();
            if (spawnPos != Vector3.zero)
            {
                GameObject p = Instantiate(powerupPrefab, spawnPos, Quaternion.identity);
                Powerup pu = p.GetComponent<Powerup>();
                if (pu != null)
                {
                    pu.lifeTime = powerupLifetime;
                }
                activeCount++;
                StartCoroutine(CountdownActive(powerupLifetime + 0.5f));
            }
        }
    }

    private IEnumerator CountdownActive(float time)
    {
        yield return new WaitForSeconds(time);
        activeCount = Mathf.Max(0, activeCount - 1);
    }

    private Vector3 FindSpawnPositionNearPlayer()
    {
        int attempts = 8;
        for (int i = 0; i < attempts; i++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float radius = Random.Range(minDistance, maxDistance);
            Vector3 offset = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
            Vector3 candidate = playerTransform.position + offset;
            
            // Snap to grid
            PlayerController pc = playerTransform.GetComponent<PlayerController>();
            if (pc != null)
            {
                float grid = Mathf.Max(0.1f, pc.gridSize);
                candidate.x = Mathf.Round(candidate.x / grid) * grid;
                candidate.z = Mathf.Round(candidate.z / grid) * grid;
            }
            
            candidate.y = playerTransform.position.y + 0.5f;

            if (Vector3.Distance(candidate, playerTransform.position) < minDistance - 0.1f) continue;

            return candidate;
        }
        return Vector3.zero;
    }
}

