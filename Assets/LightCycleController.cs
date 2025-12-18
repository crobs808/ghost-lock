using UnityEngine;

public class LightCycleController : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float gridSize = 1f;
    public GameObject trailPrefab;

    private Vector3 moveDirection = Vector3.forward;
    private bool isMoving = false;
    private Vector3 nextGridPos;

    void Start()
    {
        nextGridPos = transform.position;
    }

    void Update()
    {
        HandleInput();
        MoveOnGrid();
    }

    void HandleInput()
    {
        if (isMoving) return;
        if (Input.GetKeyDown(KeyCode.W)) SetDirection(Vector3.forward);
        else if (Input.GetKeyDown(KeyCode.S)) SetDirection(Vector3.back);
        else if (Input.GetKeyDown(KeyCode.A)) SetDirection(Vector3.left);
        else if (Input.GetKeyDown(KeyCode.D)) SetDirection(Vector3.right);
    }

    void SetDirection(Vector3 dir)
    {
        if (dir != -moveDirection) // Prevent 180 turns
        {
            moveDirection = dir;
            nextGridPos = transform.position + moveDirection * gridSize;
            isMoving = true;
        }
    }

    void MoveOnGrid()
    {
        if (!isMoving) return;
        transform.position = Vector3.MoveTowards(transform.position, nextGridPos, moveSpeed * Time.deltaTime);
        if (Vector3.Distance(transform.position, nextGridPos) < 0.01f)
        {
            transform.position = nextGridPos;
            isMoving = false;
            SpawnTrail();
        }
    }

    void SpawnTrail()
    {
        if (trailPrefab)
        {
            Instantiate(trailPrefab, transform.position, Quaternion.identity);
        }
    }
}
