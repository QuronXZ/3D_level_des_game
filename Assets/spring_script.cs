using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class spring_script : MonoBehaviour
{
    [Header("Scaling")]
    public float maxScale = 10f;
    public float growSpeed = 5f;
    public float shrinkSpeed = 8f;

    [Header("Spring Joint Settings")]
    public float springPower = 50f;
    public float damper = 5f;
    public float maxDistance = 2f;
    public float neckLength = 0.5f;
    public bool showJointInEditor = true;

    [Header("Physics")]
    public float flopForce = 8f;
    public float massMultiplier = 3f;

    private Vector3 originalScale;
    private Rigidbody headRb;
    [SerializeField] private SpringJoint springJoint;
    private bool isInflated;
    private float originalMass;

    void Start()
    {
        headRb = GetComponent<Rigidbody>();
        originalScale = transform.localScale;
        originalMass = headRb.mass;

        // Configure initial state
        headRb.isKinematic = true;
        headRb.useGravity = false;

        // Create joint in editor for visualization
        if (showJointInEditor && !Application.isPlaying)
        {
            CreateJointEditorPreview();
        }
    }

    void CreateJointEditorPreview()
    {
        springJoint = gameObject.AddComponent<SpringJoint>();
        ConfigureJoint(springJoint);
        DestroyImmediate(springJoint); // Remove after configuration
    }

    void ConfigureJoint(SpringJoint joint)
    {
        joint.connectedBody = transform.parent.GetComponent<Rigidbody>();
        joint.anchor = Vector3.zero;
        joint.autoConfigureConnectedAnchor = false;
        joint.connectedAnchor = Vector3.up * neckLength;
        joint.spring = springPower;
        joint.damper = damper;
        joint.maxDistance = maxDistance;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            ToggleInflation();
        }

        transform.localScale = Vector3.Lerp(
            transform.localScale,
            isInflated ? originalScale * maxScale : originalScale,
            Time.deltaTime * (isInflated ? growSpeed : shrinkSpeed)
        );
    }

    void ToggleInflation()
    {
        isInflated = !isInflated;

        if (isInflated)
        {
            ActivatePhysicsHead();
        }
        else
        {
            DeactivatePhysicsHead();
        }
    }

    void ActivatePhysicsHead()
    {
        // Create and configure joint
        springJoint = gameObject.AddComponent<SpringJoint>();
        ConfigureJoint(springJoint);

        // Enable physics
        headRb.isKinematic = false;
        headRb.useGravity = true;
        headRb.mass = originalMass * massMultiplier;
        headRb.AddForce(Vector3.up * flopForce, ForceMode.Impulse);
        headRb.AddTorque(Random.onUnitSphere * flopForce * 0.5f, ForceMode.Impulse);
    }

    void DeactivatePhysicsHead()
    {
        // Remove physics components
        if (springJoint != null) Destroy(springJoint);
        
        // Reset physics
        headRb.isKinematic = true;
        headRb.useGravity = false;
        headRb.linearVelocity = Vector3.zero;
        headRb.angularVelocity = Vector3.zero;
        headRb.mass = originalMass;

        // Reset transform
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    #if UNITY_EDITOR
    void OnDrawGizmos()
    {
        if (showJointInEditor && transform.parent != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(
                transform.position,
                transform.parent.TransformPoint(Vector3.up * neckLength)
            );
        }
    }
    #endif
}