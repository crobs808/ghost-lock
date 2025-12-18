using UnityEngine;

public class PowerupManager : MonoBehaviour
{
    public GameObject powerupPrefab;
    public Transform playerTransform;

    private void Start()
    {
        if (playerTransform == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) playerTransform = p.transform;
        }

        PowerupSpawner spawner = gameObject.GetComponent<PowerupSpawner>();
        if (spawner == null) spawner = gameObject.AddComponent<PowerupSpawner>();
        
        spawner.powerupPrefab = powerupPrefab;
        spawner.playerTransform = playerTransform;
        spawner.minSpawnInterval = 15f;
        spawner.maxSpawnInterval = 30f;
        spawner.minDistance = 3f;
        spawner.maxDistance = 12f;
        spawner.maxActivePowerups = 2;
        spawner.powerupLifetime = 10f;
    }
}

