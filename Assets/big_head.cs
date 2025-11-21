using StarterAssets;
using UnityEngine;

public class big_head : MonoBehaviour
{
    [Header("References")]
    public Transform headBone;
    public Transform neckBone; // Assign in Inspector
    public Animator animator;

    [Header("Scaling Settings")]
    public float maxScale = 10f; // Head inflates to 10x original size
    public float growSpeed = 5f;
    public float shrinkSpeed = 8f;
    private Vector3 originalScale;

    [Header("Physics Settings")]
    public bool enablePhysics = true;
    private Rigidbody headRb;
    private ConfigurableJoint headJoint;

    [Header("Movement Penalty")]
    public float speedPenaltyMultiplier = 0.5f; // Slowdown when head is big
    private ThirdPersonController playerController;
    private float originalMoveSpeed;
    private float originalJumpHeight;
    private float originalSprintSpeed;

    private bool isInflated = false;

    void Start()
    {
        // Initialize references
        if (headBone == null)
        {
            Debug.LogError("Head bone not assigned!");
            return;
        }

        originalScale = headBone.localScale;
        playerController = GetComponent<ThirdPersonController>();

        if (playerController != null)
        {
            originalMoveSpeed = playerController.MoveSpeed;
            originalJumpHeight = playerController.JumpHeight;
            originalSprintSpeed = playerController.SprintSpeed;
        }

        // Set up physics components at runtime
        if (enablePhysics)
        {
            SetupHeadPhysics();
        }
    }

    void SetupHeadPhysics()
    {
        // Add Rigidbody to head if missing
        headRb = headBone.GetComponent<Rigidbody>();
        if (headRb == null)
        {
            headRb = headBone.gameObject.AddComponent<Rigidbody>();
        }

        headRb.useGravity = false; // Start with physics disabled
        headRb.isKinematic = true;

        // Add ConfigurableJoint to head if missing
        headJoint = headBone.GetComponent<ConfigurableJoint>();
        if (headJoint == null && neckBone != null)
        {
            headJoint = headBone.gameObject.AddComponent<ConfigurableJoint>();

            // Ensure neck has a Rigidbody for the joint
            Rigidbody neckRb = neckBone.GetComponent<Rigidbody>();
            if (neckRb == null) neckRb = neckBone.gameObject.AddComponent<Rigidbody>();

            headJoint.connectedBody = neckRb;
            headJoint.anchor = Vector3.zero;

            // Configure joint for floppy movement
            headJoint.xMotion = ConfigurableJointMotion.Locked;
            headJoint.yMotion = ConfigurableJointMotion.Limited;
            headJoint.zMotion = ConfigurableJointMotion.Locked;

            headJoint.angularXMotion = ConfigurableJointMotion.Free;
            headJoint.angularYMotion = ConfigurableJointMotion.Free;
            headJoint.angularZMotion = ConfigurableJointMotion.Free;

            // Add springy resistance
            SoftJointLimitSpring spring = new SoftJointLimitSpring
            {
                spring = 20f,
                damper = 3f
            };
            headJoint.angularYZLimitSpring = spring;
            headJoint.angularXLimitSpring = spring;

            // Limit swing angle
            SoftJointLimit limit = new SoftJointLimit
            {
                limit = 60f
            };
            headJoint.angularYLimit = limit;
            headJoint.angularZLimit = limit;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            ToggleHeadSize();
        }

        UpdateHeadScale();
        UpdateMovementPenalty();
    }

    void ToggleHeadSize()
    {
        isInflated = !isInflated;

        if (enablePhysics)
        {
            headRb.isKinematic = !isInflated;
            headRb.useGravity = isInflated;

            // Add a random force to make the head flop dramatically
            if (isInflated) headRb.AddForce(Random.onUnitSphere * 5f, ForceMode.Impulse);
        }
    }

    void UpdateHeadScale()
    {
        float speed = isInflated ? growSpeed : shrinkSpeed;
        Vector3 targetScale = isInflated ? originalScale * maxScale : originalScale;
        headBone.localScale = Vector3.Lerp(headBone.localScale, targetScale, Time.deltaTime * speed);
    }

    void UpdateMovementPenalty()
    {
        if (playerController == null) return;

        if (isInflated)
        {
            // Slow down based on head size ratio
            float scaleRatio = headBone.localScale.y / originalScale.y;
            playerController.MoveSpeed = originalMoveSpeed / (scaleRatio * speedPenaltyMultiplier);
            playerController.SprintSpeed = originalSprintSpeed / (scaleRatio * speedPenaltyMultiplier);
            playerController.JumpHeight = originalJumpHeight / scaleRatio;
        }
        else
        {
            // Reset to original speeds
            playerController.MoveSpeed = originalMoveSpeed;
            playerController.SprintSpeed = originalSprintSpeed;
            playerController.JumpHeight = originalJumpHeight;
        }
    }
}