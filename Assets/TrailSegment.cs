using UnityEngine;

public class TrailSegment : MonoBehaviour
{
    public float lifeTime = 10f;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }
}