using StarterAssets;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DanglingHeadController : MonoBehaviour
{
    [Header("References")]
    public GameObject visualHeadMesh; // Assign your separate head mesh
    public Transform neckAnchorPoint; // Create empty GameObject at neck position

    [Header("Scaling")]
    public float maxScale = 10f;
    public float growSpeed = 5f;

    [Header("Physics")]
    public float massWhenBig = 50f;
    public float flopForce = 15f;
    public float springStrength = 80f;
    public float dragWhenBig = 2f;

    [Header("Movement Penalty")]
    [Range(0.1f, 1f)] public float speedMultiplier = 0.3f;

    // Private variables
    private Rigidbody physicsHeadRb;
    private Vector3 originalScale;
    private bool isBig = false;
    private SpringJoint springJoint;
    private ThirdPersonController playerController;
    private float originalSpeed;

    void Start()
    {
        physicsHeadRb = GetComponent<Rigidbody>();
        originalScale = visualHeadMesh.transform.localScale;
        
        // Configure initial physics state
        physicsHeadRb.isKinematic = true;
        physicsHeadRb.useGravity = false;

        playerController = GetComponentInParent<ThirdPersonController>();
        originalSpeed = playerController.MoveSpeed;

        // Create but don't immediately use the spring joint
        springJoint = gameObject.AddComponent<SpringJoint>();
        ConfigureSpringJoint(springJoint);
        Destroy(springJoint); // We'll recreate it when needed
    }

    void ConfigureSpringJoint(SpringJoint joint)
    {
        joint.connectedBody = neckAnchorPoint.GetComponent<Rigidbody>();
        joint.spring = springStrength;
        joint.damper = 5f;
        joint.maxDistance = 0.5f;
        joint.minDistance = 0f;
        joint.enableCollision = true;
        joint.anchor = Vector3.zero;
        joint.connectedAnchor = Vector3.zero;
        joint.tolerance = 0.025f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            ToggleHeadState();
        }

        UpdateHeadScale();
    }

    void ToggleHeadState()
    {
        isBig = !isBig;

        if (isBig)
        {
            ActivateBigHead();
        }
        else
        {
            DeactivateBigHead();
        }
    }

    void ActivateBigHead()
    {
        // Create new spring joint
        springJoint = gameObject.AddComponent<SpringJoint>();
        ConfigureSpringJoint(springJoint);

        // Enable physics
        physicsHeadRb.isKinematic = false;
        physicsHeadRb.useGravity = true;
        physicsHeadRb.mass = massWhenBig;
        physicsHeadRb.linearDamping = dragWhenBig;

        // Apply initial flop force
        physicsHeadRb.AddForce(Random.onUnitSphere * flopForce, ForceMode.Impulse);
        physicsHeadRb.AddTorque(Random.onUnitSphere * flopForce * 0.5f, ForceMode.Impulse);

        // Slow down player
        playerController.MoveSpeed = originalSpeed * speedMultiplier;
        playerController.SprintSpeed = originalSpeed * speedMultiplier * 0.8f;
    }

    void DeactivateBigHead()
    {
        // Remove physics components
        if (springJoint != null) Destroy(springJoint);
        
        // Reset physics
        physicsHeadRb.isKinematic = true;
        physicsHeadRb.useGravity = false;
        physicsHeadRb.linearVelocity = Vector3.zero;
        physicsHeadRb.angularVelocity = Vector3.zero;

        // Reset position/rotation
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        // Restore player speed
        playerController.MoveSpeed = originalSpeed;
        playerController.SprintSpeed = originalSpeed * 1.5f;
    }

    void UpdateHeadScale()
    {
        float targetScale = isBig ? maxScale : 1f;
        visualHeadMesh.transform.localScale = Vector3.Lerp(
            visualHeadMesh.transform.localScale,
            originalScale * targetScale,
            Time.deltaTime * (isBig ? growSpeed : growSpeed * 2)
        );
    }
}