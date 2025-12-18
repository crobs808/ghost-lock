
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float gridSize = 1f;
    public GameObject trailPrefab;
    private Vector3 moveDirection = Vector3.forward; // Start moving forward
    private Rigidbody rb;
    private bool trailEnabled = false; // Trail disabled by default
    private float baseSpeed;
    private float speedBoostEndTime = 0f;
    public float jumpForce = 10f;
    private bool isGrounded = true;
    private float verticalVelocity = 0f;
    private float gravity = 20f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        // Freeze rotation so the physics engine doesn't spin the rigidbody
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        // Use kinematic for controlled movement
        rb.isKinematic = true;
        // Snap to grid at start and set to above the floor
        Vector3 startPos = SnapToGrid(transform.position);
        startPos.y = 1f; // Spawn above the floor
        transform.position = startPos;
        baseSpeed = moveSpeed;
    }

    private void Update()
    {
        HandleInput();
    }

    private void FixedUpdate()
    {
        MoveOnGrid();
        
        // Check if speed boost expired
        if (Time.time >= speedBoostEndTime && moveSpeed != baseSpeed)
        {
            moveSpeed = baseSpeed;
        }

        // Apply manual gravity for jumping
        if (!isGrounded)
        {
            verticalVelocity -= gravity * Time.fixedDeltaTime;
        }

        // Check if grounded (raycast down - only if very close to floor)
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, 0.7f))
        {
            isGrounded = true;
            verticalVelocity = 0f; // Reset velocity when grounded
        }
        else
        {
            isGrounded = false;
        }

        // Apply vertical movement
        if (verticalVelocity != 0f)
        {
            Vector3 newPos = transform.position + Vector3.up * verticalVelocity * Time.fixedDeltaTime;
            rb.MovePosition(newPos);
        }
    }

    private void HandleInput()
    {
        if (Keyboard.current == null) return;

        // Toggle trail with T key
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            trailEnabled = !trailEnabled;
            Debug.Log("Trail toggled: " + trailEnabled);
        }

        // Jump with spacebar
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            verticalVelocity = jumpForce;
            isGrounded = false;
            Debug.Log("Jump! verticalVelocity: " + verticalVelocity);
        }

        Vector3 newDirection = moveDirection; // Start with current direction

        // WASD or Arrow Keys
        if (Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            newDirection = moveDirection; // Continue forward
        }
        else if (Keyboard.current.sKey.wasPressedThisFrame || Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            newDirection = -moveDirection; // Turn 180 degrees (will be blocked below)
        }
        else if (Keyboard.current.dKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            // Turn right (90 degrees clockwise around Y axis)
            newDirection = new Vector3(moveDirection.z, 0, -moveDirection.x);
        }
        else if (Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            // Turn left (90 degrees counter-clockwise around Y axis)
            newDirection = new Vector3(-moveDirection.z, 0, moveDirection.x);
        }

        // Only change direction if it's different from current and NOT a 180-degree turn
        if (newDirection != moveDirection && newDirection != Vector3.zero && newDirection != -moveDirection)
        {
            moveDirection = newDirection;
            // Rotate model to face the new direction
            RotateToDirection(moveDirection);
        }
    }
    
    private void RotateToDirection(Vector3 direction)
    {
        // Calculate the rotation needed to face this direction
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        // Apply rotation smoothly
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
    }

    private void MoveOnGrid()
    {
        // Move continuously in the current direction
        Vector3 targetPos = transform.position + moveDirection * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(targetPos);

        // Spawn trail every frame when enabled
        if (trailEnabled)
        {
            SpawnTrail();
        }
    }

    private bool IsOnGrid(Vector3 pos)
    {
        float epsilon = 0.05f;
        return Mathf.Abs(Mathf.Repeat(pos.x, gridSize)) < epsilon && Mathf.Abs(Mathf.Repeat(pos.z, gridSize)) < epsilon;
    }

    private Vector3 SnapToGrid(Vector3 pos)
    {
        float x = Mathf.Round(pos.x / gridSize) * gridSize;
        float z = Mathf.Round(pos.z / gridSize) * gridSize;
        return new Vector3(x, pos.y, z);
    }

    private void SpawnTrail()
    {
        if (trailPrefab)
        {
            Instantiate(trailPrefab, transform.position, Quaternion.identity);
        }
    }

    public Vector3 GetMoveDirection()
    {
        return moveDirection;
    }

    public void ApplySpeedBoost(float multiplier, float duration)
    {
        moveSpeed = baseSpeed * multiplier;
        speedBoostEndTime = Time.time + duration;
    }
}
