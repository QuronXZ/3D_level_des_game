using StarterAssets;
using UnityEngine;

public class HeadScaler : MonoBehaviour
{
    public Transform headBone;
    public Transform neckBone; // assign this manually
    public float maxScale = 0.2f;
    public float growSpeed = 0.5f;
    public float shrinkSpeed = 1f;
    public bool isGrowing = false;
    private Vector3 originalScale;
    //private CharacterController controller;
    private ThirdPersonController playerController;
    private float originalMoveSpeed;
    private float originalJumpHeight;
    private float originalSprintSpeed;
    //public Animator animator;

    private Rigidbody headRb;
    private ConfigurableJoint headJoint;



    void Start()
    {
        if (headBone == null)
        {
            //animator = GetComponent<Animator>();
            Debug.LogWarning("Head bone not assigned!");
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


        // Add Rigidbody and Joint at runtime (optional)
        headRb = headBone.GetComponent<Rigidbody>();
        if (headRb == null)
        {
            headRb = headBone.gameObject.AddComponent<Rigidbody>();
            headRb.useGravity = false;
            headRb.isKinematic = true;
        }

        // headJoint = headBone.GetComponent<ConfigurableJoint>();
        // if (headJoint == null)
        // {
        //     headJoint = headBone.gameObject.AddComponent<ConfigurableJoint>();
        //     headJoint.connectedBody = neckBone.GetComponent<Rigidbody>() ?? neckBone.gameObject.AddComponent<Rigidbody>();
        //     headJoint.xMotion = ConfigurableJointMotion.Free;
        //     headJoint.yMotion = ConfigurableJointMotion.Free;
        //     headJoint.zMotion = ConfigurableJointMotion.Free;
        //     headJoint.angularXMotion = ConfigurableJointMotion.Limited;
        //     headJoint.angularYMotion = ConfigurableJointMotion.Limited;
        //     headJoint.angularZMotion = ConfigurableJointMotion.Limited;

        //     SoftJointLimitSpring spring = new SoftJointLimitSpring();
        //     spring.spring = 10f;
        //     spring.damper = 5f;

        //     headJoint.angularXLimitSpring = spring;
        //     headJoint.angularYZLimitSpring = spring;

        //     SoftJointLimit limit = new SoftJointLimit();
        //     limit.limit = 45f; // limit swinging to ±45 degrees

        //     headJoint.lowAngularXLimit = limit;
        //     headJoint.highAngularXLimit = limit;
        //     headJoint.angularYLimit = limit;
        //     headJoint.angularZLimit = limit;

        //     headJoint.anchor = Vector3.zero;
        //     headJoint.autoConfigureConnectedAnchor = true;

        //     headJoint.enableCollision = true; // So it hits the ground
        //}


        // Ensure head starts at normal size
        headBone.localScale = originalScale;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F)) // Toggle growth/shrink
        {
            isGrowing = !isGrowing;


            if (isGrowing)
            {
                // Enable physics
                headRb.isKinematic = false;
                headRb.useGravity = true;
            }
            else
            {
                // Disable physics and reset position
                headRb.isKinematic = true;
                headRb.useGravity = false;
                headBone.localPosition = Vector3.zero;
                headBone.localRotation = Quaternion.identity;
            }
        }

        float speed = isGrowing ? growSpeed : shrinkSpeed;
        Vector3 targetScale = isGrowing ? originalScale * maxScale : originalScale;
        Vector3 targetneckScale = isGrowing ? originalScale * maxScale : originalScale;
        headBone.localScale = Vector3.Lerp(headBone.localScale, targetScale, Time.deltaTime * speed);
        //neckBone.localScale = Vector3.Lerp(neckBone.localScale, new Vector3(1f, targetScale.y, 1f), Time.deltaTime * speed);

        // Dynamically update movement speed based on current head size
        if (playerController != null)
        {
            float currentScaleRatio = headBone.localScale.magnitude / originalScale.magnitude;
            if (isGrowing)
            {


                // Slow down based on how large the head is
                playerController.MoveSpeed = originalMoveSpeed / currentScaleRatio + 2;
                playerController.JumpHeight = originalJumpHeight / currentScaleRatio+2;
                playerController.SprintSpeed = originalSprintSpeed / currentScaleRatio;
                //neckBone.localScale = new Vector3(1f, 2.5f, 1f); // Makes neck 2.5x longer


            }
            else
            {
                // Restore to original move speed
                playerController.MoveSpeed = originalMoveSpeed;
                playerController.JumpHeight = originalJumpHeight;
                playerController.SprintSpeed = originalSprintSpeed;
                //neckBone.localScale = new Vector3(1f, 1f, 1f); // Makes neck 2.5x longer


            }
        }
        
        // if (isGrowing && Input.GetKeyDown(KeyCode.Space))
        // {
        //     // Rock headbang
        //     Rigidbody body = GetComponent<Rigidbody>();
        //     if (body != null)
        //     {
        //         Vector3 downForce = -transform.up * 8f; // Tune this
        //         body.AddForce(downForce, ForceMode.Impulse);
        //     }
        // }   



    }
}
