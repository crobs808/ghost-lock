using UnityEngine;

public class Powerup : MonoBehaviour
{
    public float speedMultiplier = 1.5f;
    public float duration = 3f;
    public float lifeTime = 10f;
    private bool collected = false;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player") && !collected)
        {
            collected = true;
            PlayerController player = collision.GetComponent<PlayerController>();
            if (player != null)
            {
                player.ApplySpeedBoost(speedMultiplier, duration);
            }
            Destroy(gameObject);
        }
    }
}
