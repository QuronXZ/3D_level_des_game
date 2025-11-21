using System.Collections;
using UnityEngine;

public class headbang_script : MonoBehaviour

// {
//     public Transform playerBody;             // Reference to player’s main body
//     public float bangRadius = 0.2f;          // Radius around body to bang
//     public float bangDuration = 0.2f;        // Time to bang on one side
//     public int bangCount = 6;                // How many bounces
//     public float bounceHeight = 0.1f;        // Head lift after hitting ground
//     public Collider headCollider, bodyCollider;
//     private bool isBanging = false;

//     void Update()
//     {
//         //Physics.IgnoreCollision(headCollider, bodyCollider);

//         if (Input.GetKeyDown(KeyCode.E) && !isBanging)
//         {
//             StartCoroutine(BangHead());
//         }
//     }

//     private System.Collections.IEnumerator BangHead()
//     {
//         isBanging = true;


//         Vector3 center = playerBody.position;

//         for (int i = 0; i < bangCount; i++)
//         {
//             // Alternate left/right
//             float side = (i % 2 == 0) ? 1f : -1f;

//             Vector3 targetPos = center + playerBody.right * side * bangRadius;
//             targetPos.y = center.y - 1.0f; // Floor level

//             Vector3 midPoint = targetPos + Vector3.up * bounceHeight;

//             float elapsed = 0f;
//             Vector3 startPos = transform.position;
//             Quaternion startRot = transform.rotation;
//             Quaternion targetRot = Quaternion.Euler(Random.Range(-15f, 15f), 0f, side * 40f);

//             while (elapsed < bangDuration)
//             {
//                 elapsed += Time.deltaTime;
//                 float t = elapsed / bangDuration;

//                 // Downward curve – bounce shape
//                 Vector3 curvedPos = Vector3.Lerp(Vector3.Lerp(startPos, midPoint, t), Vector3.Lerp(midPoint, targetPos, t), t);
//                 Quaternion rot = Quaternion.Lerp(startRot, targetRot, t);

//                 transform.position = curvedPos;
//                 transform.rotation = rot;

//                 yield return null;
//             }

//             transform.position = targetPos;
//         }

//         isBanging = false;
//     }
// }




{
    public Transform player;
    public Transform neckPoint; // Empty GameObject on neck
    public float followRadius = 0.5f;
    public float followForce = 30f;
    public float maxDistance = 1.5f;
    public float bangForce = 8f;
    public float bangCooldown = 1f;

    private Rigidbody rb;
    private bool isBanging = false;
    private float lastBangTime;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (!isBanging)
        {
            KeepHeadNearPlayer();
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && Time.time > lastBangTime + bangCooldown)
        {
            StartCoroutine(BangHead());
        }
    }

    void KeepHeadNearPlayer()
    {
        Vector3 toNeck = neckPoint.position - transform.position;
        float distance = toNeck.magnitude;

        if (distance > followRadius)
        {
            Vector3 forceDir = toNeck.normalized;
            float clampedDistance = Mathf.Clamp(distance, 0, maxDistance);
            rb.AddForce(forceDir * followForce * clampedDistance);
        }
    }

    System.Collections.IEnumerator BangHead()
    {
        isBanging = true;
        lastBangTime = Time.time;

        // Step 1: Lift to neck point briefly
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = neckPoint.position;

        yield return new WaitForSeconds(0.1f); // Optional slight delay

        // Step 2: Launch to random point
        Vector3 randomDir = Random.onUnitSphere;
        randomDir.y = -Mathf.Abs(randomDir.y); // Ensure it's downward-ish
        randomDir.Normalize();

        Vector3 launchTarget = neckPoint.position + randomDir * Random.Range(0.3f, 0.6f);
        Vector3 bangDirection = (launchTarget - neckPoint.position).normalized;

        rb.AddForce(bangDirection * bangForce, ForceMode.Impulse);

        yield return new WaitForSeconds(0.5f); // Simulate bang time
        isBanging = false;
    }
}
