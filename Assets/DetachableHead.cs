using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DetachableHead : MonoBehaviour
{
    [Header("Scaling Settings")]
    public float maxScale = 10f;
    public float growSpeed = 5f;
    public float shrinkSpeed = 8f;
    public float weightMultiplier = 3f;

    [Header("Physics Settings")]
    public float flopForce = 5f;
    public float dragForce = 2f; // How strongly the head follows the player
    public float maxDragDistance = 3f; // How far the head can stretch from player

    private Vector3 originalScale;
    private float originalMass;
    private Rigidbody headRb;
    private bool isInflated = false;
    private Transform originalParent;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private GameObject playerBody;
    private SpringJoint dragJoint;
    private Vector3 neckPivotPosition;

    void Start()
    {
        headRb = GetComponent<Rigidbody>();
        originalScale = transform.localScale;
        originalMass = headRb.mass;
        originalParent = transform.parent;
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
        
        // Find the player body (assuming it's the parent armature)
        playerBody = transform.root.gameObject;
        
        // Create neck pivot point
        neckPivotPosition = transform.position;
        
        // Start with physics disabled
        headRb.isKinematic = true;
        headRb.useGravity = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            ToggleInflation();
        }

        UpdateScaling();
    }

    void FixedUpdate()
    {
        if (isInflated)
        {
            ApplyDragForce();
        }
    }

    void ToggleInflation()
    {
        isInflated = !isInflated;

        if (isInflated)
        {
            // Detach from armature
            transform.SetParent(null);
            
            // Enable physics
            headRb.isKinematic = false;
            headRb.useGravity = true;
            headRb.mass = originalMass * maxScale * weightMultiplier;
            
            // Create drag joint
            dragJoint = gameObject.AddComponent<SpringJoint>();
            dragJoint.connectedBody = playerBody.GetComponent<Rigidbody>();
            dragJoint.spring = dragForce;
            dragJoint.damper = 1f;
            dragJoint.maxDistance = maxDragDistance;
            dragJoint.anchor = neckPivotPosition - transform.position;
            
            // Apply initial flop force
            headRb.AddForce(Vector3.up * flopForce, ForceMode.Impulse);
            headRb.AddTorque(Random.onUnitSphere * flopForce, ForceMode.Impulse);
        }
        else
        {
            // Remove physics joint
            if (dragJoint != null) Destroy(dragJoint);
            
            // Reattach to armature
            transform.SetParent(originalParent);
            transform.localPosition = originalPosition;
            transform.localRotation = originalRotation;
            
            // Disable physics
            headRb.isKinematic = true;
            headRb.useGravity = false;
            headRb.linearVelocity = Vector3.zero;
            headRb.angularVelocity = Vector3.zero;
            headRb.mass = originalMass;
        }
    }

    void ApplyDragForce()
    {
        // Additional force to keep head near player
        Vector3 directionToPlayer = (playerBody.transform.position - transform.position).normalized;
        float distance = Vector3.Distance(playerBody.transform.position, transform.position);
        
        if (distance > maxDragDistance * 0.8f)
        {
            headRb.AddForce(directionToPlayer * dragForce * 2f, ForceMode.Force);
        }
    }

    void UpdateScaling()
    {
        float speed = isInflated ? growSpeed : shrinkSpeed;
        Vector3 targetScale = isInflated ? originalScale * maxScale : originalScale;
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * speed);
    }
}