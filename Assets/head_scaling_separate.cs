using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class HeadScalingSeparate : MonoBehaviour
{
    [Header("Scaling Settings")]
    public float maxScale = 10f;
    public float growSpeed = 5f;
    public float shrinkSpeed = 8f;
    public float weightMultiplier = 2f;

    [Header("Physics Settings")]
    public float flopForce = 5f;
    public Vector3 flopDirection = new Vector3(0.2f, 0.5f, 0.2f);
    public float swingFrequency = 2f; // Speed of swinging motion
    public float swingAmplitude = 30f; // How far it swings (in degrees)

    private Vector3 originalScale;
    private float originalMass;
    private Rigidbody headRb;
    private bool isInflated = false;
    private float swingTimer = 0f;
    private ConfigurableJoint headJoint;

    void Start()
    {
        headRb = GetComponent<Rigidbody>();
        originalScale = transform.localScale;
        originalMass = headRb.mass;

        // Set up the joint for swinging motion
        headJoint = gameObject.AddComponent<ConfigurableJoint>();
        SetupHeadJoint();
    }

    void SetupHeadJoint()
    {
        // Configure joint for pendulum-like swinging
        headJoint.connectedBody = transform.parent.GetComponent<Rigidbody>();
        headJoint.anchor = Vector3.zero;
        
        // Lock linear movement
        headJoint.xMotion = ConfigurableJointMotion.Locked;
        headJoint.yMotion = ConfigurableJointMotion.Locked;
        headJoint.zMotion = ConfigurableJointMotion.Locked;
        
        // Allow rotation only on X-axis (forward/back swing)
        headJoint.angularXMotion = ConfigurableJointMotion.Free;
        headJoint.angularYMotion = ConfigurableJointMotion.Locked;
        headJoint.angularZMotion = ConfigurableJointMotion.Locked;
        
        // Add spring to create swinging motion
        SoftJointLimitSpring spring = new SoftJointLimitSpring
        {
            spring = 50f,
            damper = 5f
        };
        headJoint.angularXLimitSpring = spring;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            ToggleInflation();
        }

        UpdateScaling();
        
        if (isInflated)
        {
            ApplySwingingMotion();
        }
    }

    void ToggleInflation()
    {
        isInflated = !isInflated;

        if (isInflated)
        {
            // Initial force to start swinging
            Vector3 force = new Vector3(
                flopDirection.x * flopForce,
                flopDirection.y * flopForce,
                flopDirection.z * flopForce
            );
            headRb.AddForce(force, ForceMode.Impulse);
            
            // Add torque to start swinging motion
            headRb.AddTorque(transform.right * flopForce * 0.5f, ForceMode.Impulse);
        }

        headRb.mass = isInflated ? originalMass * maxScale * weightMultiplier : originalMass;
    }

    void ApplySwingingMotion()
    {
        // Create a gentle swinging motion using sine wave
        swingTimer += Time.deltaTime * swingFrequency;
        float swingAngle = Mathf.Sin(swingTimer) * swingAmplitude;
        
        // Apply the swing as torque
        headRb.AddTorque(transform.right * swingAngle * 0.1f);
    }

    void UpdateScaling()
    {
        float speed = isInflated ? growSpeed : shrinkSpeed;
        Vector3 targetScale = isInflated ? originalScale * maxScale : originalScale;
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * speed);
    }
}