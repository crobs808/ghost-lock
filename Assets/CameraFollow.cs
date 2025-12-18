using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float cameraDistance = 12f;
    public float cameraHeight = 8f;
    public float followSpeed = 5f;
    private Vector3 velocity = Vector3.zero;
    private PlayerController playerController;

    void Start()
    {
        // Set wider field of view
        GetComponent<Camera>().fieldOfView = 70f;
        
        // Auto-find player if target not set
        if (target == null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
                target = player.transform;
        }
        
        if (target != null)
            playerController = target.GetComponent<PlayerController>();
    }

    void LateUpdate()
    {
        if (target == null || playerController == null) return;

        // Get player's facing direction and rotate camera offset accordingly
        Vector3 playerDirection = playerController.GetMoveDirection();
        
        // Position camera behind player based on their facing direction
        Vector3 cameraOffset = -playerDirection * cameraDistance + Vector3.up * cameraHeight;
        Vector3 desiredPosition = target.position + cameraOffset;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, 0.3f);
        
        // Always look at the player
        transform.LookAt(target.position + Vector3.up * 1f);
    }
}
