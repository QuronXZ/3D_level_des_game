using UnityEngine;

public class hopping_head : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    private Rigidbody rb;
    private Vector3 movementInput;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    
    void Update()
    {
        // Get input for movement
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        
        // Store movement input (normalized to prevent diagonal movement being faster)
        movementInput = new Vector3(horizontal, 0f, vertical).normalized;

    }
    
    void FixedUpdate()
    {
        // Apply movement force while in the air (for better air control)
        if (movementInput.magnitude > 0.1f)
        {
            Vector3 moveDirection = new Vector3(movementInput.x, 0f, movementInput.z);
            rb.AddForce(moveDirection * moveSpeed * 0.5f, ForceMode.Acceleration);
        }
    }
    
    
    
}