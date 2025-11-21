using UnityEngine;
using System.Collections;

public class new_head : MonoBehaviour

// {
//     [Header("References")]
//     public Transform playerBody; // Player root position
//     public Transform neckPoint;  // Where the head is normally attached

//     [Header("Physics Settings")]
//     public float maxRadius = 2f;        // Max distance from player
//     public float followForce = 50f;     // Force pulling head towards player
//     public float dragOnGround = 5f;     // Head slows down when on ground
//     public float headMass = 20f;        // Makes it heavy

//     [Header("Bang Settings")]
//     public float bangForce = 10f;       // Launch force for bang
//     public float liftHeight = 1.5f;     // How high it lifts before throw
//     public float bangCooldown = 1f;     // Prevents spamming

//     private Rigidbody rb;
//     private bool isBanging = false;
//     private float lastBangTime = -999f;

//     void Start()
//     {
//         rb = GetComponent<Rigidbody>();
//         rb.mass = headMass;
//         rb.linearDamping = dragOnGround;
//     }

//     void FixedUpdate()
//     {
//         // Keep head close to player (tether)
//         Vector3 toPlayer = playerBody.position - transform.position;
//         float dist = toPlayer.magnitude;
//         Debug.Log("Distance of head: "+ toPlayer);

//         if (!isBanging && dist > maxRadius)
//         {
//             // Pull towards player
//             rb.AddForce(toPlayer.normalized * followForce);
//         }
//     }

//     void Update()
//     {
//         // Bang trigger
//         if (Input.GetKeyDown(KeyCode.E) && Time.time - lastBangTime > bangCooldown)
//         {
//             StartCoroutine(BangHead());
//             lastBangTime = Time.time;
//         }
//     }

//     IEnumerator BangHead()
//     {
//         isBanging = true;

//         // Step 1: Move to neck point (simulate "pick up")
//         rb.isKinematic = true; // Temporarily disable physics
//         float t = 0f;
//         Vector3 startPos = transform.position;

//         while (t < 1f)
//         {
//             t += Time.deltaTime * 5f;
//             transform.position = Vector3.Lerp(startPos, neckPoint.position, t);
//             yield return null;
//         }

//         yield return new WaitForSeconds(0.1f);

//         // Step 2: Throw to random point within radius
//         rb.isKinematic = false;
//         Vector2 randomCircle = Random.insideUnitCircle * (maxRadius * 0.9f);
//         Vector3 targetPos = playerBody.position + new Vector3(randomCircle.x, 0, randomCircle.y);

//         Vector3 throwDir = (targetPos - transform.position).normalized + Vector3.up * 0.3f;
//         rb.AddForce(throwDir * bangForce, ForceMode.Impulse);

//         yield return new WaitForSeconds(0.5f); // Let it fly

//         isBanging = false;
//     }
// }









// {
//     public Transform playerBody;      // Assign the player root
//     public float neckLength = 1.5f;   // Max distance from player
//     public float followSpeed = 8f;    // How quickly it keeps up
//     public float bangForce = 8f;      // Force when banging
//     public int debugLogInterval = 20; // Frames between debug prints

//     private Rigidbody rb;
//     private Vector3 bangTarget;
//     private bool isBanging = false;
//     private int frameCounter = 0;

//     void Start()
//     {
//         rb = GetComponent<Rigidbody>();
//     }

//     void Update()
//     {
//         // Debug circle for neck radius
//         DebugDrawCircle(playerBody.position, neckLength, Color.yellow);

//         // Press E to bang head
//         if (Input.GetKeyDown(KeyCode.E) && !isBanging)
//         {
//             StartBanging();
//         }

//         // Keep head close to body (fixed neck length)
//         if (!isBanging)
//         {
//             Vector3 toBody = playerBody.position - transform.position;
//             float dist = toBody.magnitude;

//             if (dist > neckLength)
//             {
//                 // Pull back instantly to max neck length
//                 Vector3 clampedPos = playerBody.position - toBody.normalized * neckLength;
//                 transform.position = Vector3.MoveTowards(transform.position, clampedPos, followSpeed * Time.deltaTime);
//             }
//             else
//             {
//                 // Smooth follow with drag effect
//                 transform.position = Vector3.MoveTowards(transform.position, playerBody.position - toBody.normalized * neckLength, followSpeed * Time.deltaTime);
//             }
//         }

//         // Debug logging at intervals
//         frameCounter++;
//         if (frameCounter % debugLogInterval == 0)
//         {
//             Debug.Log($"[HEAD DEBUG] Distance={Vector3.Distance(transform.position, playerBody.position):F2}, " +
//                       $"IsBanging={isBanging}, Velocity={rb.linearVelocity.magnitude:F2}, Target={bangTarget}");
//         }
//     }

//     void FixedUpdate()
//     {
//         if (isBanging)
//         {
//             Vector3 dir = (bangTarget - transform.position).normalized;
//             rb.linearVelocity = dir * bangForce;

//             // Stop banging when close to target
//             if (Vector3.Distance(transform.position, bangTarget) < 0.1f)
//             {
//                 isBanging = false;
//                 rb.linearVelocity = Vector3.zero;
//             }
//         }
//     }

//     void StartBanging()
//     {
//         // Choose a random point inside the circle, but NOT at the neck
//         Vector2 randomCircle = Random.insideUnitCircle * (neckLength * 0.8f);
//         bangTarget = playerBody.position + new Vector3(randomCircle.x, -1f, randomCircle.y);

//         isBanging = true;
//     }

//     void DebugDrawCircle(Vector3 center, float radius, Color color)
//     {
//         int segments = 32;
//         float angleStep = 360f / segments;
//         Vector3 prevPoint = center + new Vector3(Mathf.Cos(0), 0, Mathf.Sin(0)) * radius;

//         for (int i = 1; i <= segments; i++)
//         {
//             float angle = angleStep * i * Mathf.Deg2Rad;
//             Vector3 nextPoint = center + new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius;
//             Debug.DrawLine(prevPoint, nextPoint, color);
//             prevPoint = nextPoint;
//         }
//     }
// }







// {
//     [Header("References")]
//     public Transform playerBody; // Player root
//     public float neckLength = 1.5f; // Max distance
//     public float followSpeed = 8f;
//     public float bangForce = 8f;
//     public float bangLift = 0.5f;
//     public float bangDuration = 0.5f; // Time it moves toward bang target
//     public int debugLogInterval = 20;

//     private Rigidbody rb;
//     private Vector3 bangTarget;
//     private bool isBanging = false;
//     private float bangTimer = 0f;
//     private int frameCounter = 0;

//     void Start()
//     {
//         rb = GetComponent<Rigidbody>();
//     }

//     void Update()
//     {
//         DebugDrawCircle(playerBody.position, neckLength, Color.yellow);

//         // Trigger bang
//         if (Input.GetKeyDown(KeyCode.E) && !isBanging)
//         {
//             StartBanging();
//         }

//         // If not banging, keep head at neck length with smooth follow
//         if (!isBanging)
//         {
//             Vector3 toBody = playerBody.position - transform.position;
//             float dist = toBody.magnitude;

//             // Clamp distance to neckLength, but keep smooth movement
//             Vector3 desiredPos = playerBody.position - toBody.normalized * neckLength;
//             transform.position = Vector3.MoveTowards(transform.position, desiredPos, followSpeed * Time.deltaTime);
//         }

//         // Debug output
//         frameCounter++;
//         if (frameCounter % debugLogInterval == 0)
//         {
//             Debug.Log($"[HEAD DEBUG] Dist={Vector3.Distance(transform.position, playerBody.position):F2}, " +
//                       $"IsBanging={isBanging}, Vel={rb.linearVelocity.magnitude:F2}, Target={bangTarget}");
//         }
//     }

//     void FixedUpdate()
//     {
//         if (isBanging)
//         {
//             bangTimer += Time.fixedDeltaTime;
//             Vector3 dir = (bangTarget - transform.position).normalized;

//             // Apply force toward bang target
//             rb.linearVelocity = dir * bangForce;

//             // Stop banging after timer or if close enough
//             if (bangTimer >= bangDuration || Vector3.Distance(transform.position, bangTarget) < 0.1f)
//             {
//                 isBanging = false;
//                 bangTimer = 0f;
//                 rb.linearVelocity = Vector3.zero;
//             }
//         }
//     }

//     void StartBanging()
//     {
//         // Pick random target in circle
//         Vector2 randomCircle = Random.insideUnitCircle * (neckLength * 0.8f);
//         bangTarget = playerBody.position + new Vector3(randomCircle.x, -1f + bangLift, randomCircle.y);

//         isBanging = true;
//         bangTimer = 0f;
//     }

//     void DebugDrawCircle(Vector3 center, float radius, Color color)
//     {
//         int segments = 32;
//         float angleStep = Mathf.PI * 2f / segments;
//         Vector3 prevPoint = center + new Vector3(Mathf.Cos(0), 0, Mathf.Sin(0)) * radius;

//         for (int i = 1; i <= segments; i++)
//         {
//             float angle = angleStep * i;
//             Vector3 nextPoint = center + new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius;
//             Debug.DrawLine(prevPoint, nextPoint, color);
//             prevPoint = nextPoint;
//         }
//     }
// }






// {
//     [Header("References")]
//     public Transform playerBody;   // root of player (assign in inspector)
//     public Transform neckPoint;    // neck point (assign in inspector)
//     public Collider headCollider;  // head collider (assign or auto-find)

//     [Header("Follow (idle)")]
//     public float neckLength = 1.5f;      // radius from player where head should sit
//     public float followSpeed = 8f;       // how fast head follows player when idle

//     [Header("Bang (timings & motion)")]
//     public float midMoveTime = 0.18f;    // time to move to neck midpoint
//     public float neckHoldTime = 0.12f;   // hold at neck before launch
//     public float bangForce = 8f;         // impulse force for launch
//     public float bangUpwards = 0.6f;     // upward multiplier for launch arc
//     public float targetRadiusRatio = 0.8f; // % of neckLength to pick target inside
//     public float bangTimeout = 2.0f;     // fallback timeout for bang

//     [Header("Physics / tuning")]
//     public float headMass = 20f;
//     public float groundDrag = 5f;
//     public float stopDistance = 0.15f;   // when considered "arrived" at target

//     [Header("Debug")]
//     public int debugLogIntervalFrames = 20;
//     public Color radiusColor = Color.yellow;

//     // runtime
//     Rigidbody rb;
//     Collider[] playerColliders;
//     bool isBanging = false;
//     Vector3 bangTarget;
//     int frameCounter = 0;

//     void Start()
//     {
//         rb = GetComponent<Rigidbody>();
//         rb.mass = headMass;
//         rb.linearDamping = groundDrag;
//         rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

//         if (headCollider == null)
//             headCollider = GetComponent<Collider>();

//         // auto-find player colliders (so we can ignore collisions during bang)
//         if (playerBody != null)
//             playerColliders = playerBody.GetComponentsInChildren<Collider>();
//     }

//     void Update()
//     {
//         // debug circle in scene view
//         DebugDrawCircle(playerBody.position, neckLength, radiusColor);

//         // bang trigger
//         if (Input.GetKeyDown(KeyCode.E) && !isBanging)
//         {
//             StartCoroutine(BangSequence());
//         }

//         // Debug logging
//         frameCounter++;
//         if (frameCounter % debugLogIntervalFrames == 0)
//         {
//             Debug.Log($"[HEAD] pos={transform.position:F2} distToPlayer={Vector3.Distance(transform.position, playerBody.position):F2} isBanging={isBanging}");
//         }
//     }

//     void FixedUpdate()
//     {
//         // idle follow behavior (only when not banging)
//         if (!isBanging)
//         {
//             Vector3 toBody = playerBody.position - transform.position;
//             Vector3 desiredPos = playerBody.position - toBody.normalized * neckLength;

//             // move smoothly towards the desired tether point (so it stays near the body)
//             transform.position = Vector3.MoveTowards(transform.position, desiredPos, followSpeed * Time.fixedDeltaTime);

//             // zero vertical velocity (so it hugs the floor). If you want physics-based vertical, modify this.
//             Vector3 v = rb.linearVelocity;
//             v.y = Mathf.Lerp(v.y, 0f, 10f * Time.fixedDeltaTime);
//             rb.linearVelocity = v;
//         }
//     }

//     IEnumerator BangSequence()
//     {
//         isBanging = true;

//         // 1) choose a random target within circle on ground (y based on player's ground)
//         Vector2 rand = Random.insideUnitCircle * (neckLength * targetRadiusRatio);
//         // Use player's y as ground baseline (adjust if your floor is at different height)
//         bangTarget = playerBody.position + new Vector3(rand.x, 0f, rand.y);

//         // 2) disable collisions between head and player so head doesn't push player
//         if (playerColliders != null && headCollider != null)
//         {
//             foreach (var c in playerColliders)
//             {
//                 if (c != headCollider) Physics.IgnoreCollision(headCollider, c, true);
//             }
//         }

//         // 3) Move smoothly to neck midpoint (upright)
//         Vector3 startPos = transform.position;
//         Vector3 midPos = neckPoint.position + Vector3.up * 0.05f; // slightly above neck for upright feel
//         Quaternion startRot = transform.rotation;
//         Quaternion midRot = Quaternion.LookRotation(playerBody.forward, Vector3.up); // face same forward

//         float t = 0f;
//         float duration = Mathf.Max(0.01f, midMoveTime);
//         // temporarily disable physics while we place it precisely
//         bool prevKinematic = rb.isKinematic;
//         rb.isKinematic = true;

//         while (t < 1f)
//         {
//             t += Time.deltaTime / duration;
//             transform.position = Vector3.Lerp(startPos, midPos, t);
//             transform.rotation = Quaternion.Slerp(startRot, midRot, t);
//             yield return null;
//         }

//         // small hold so player sees upright moment
//         yield return new WaitForSeconds(neckHoldTime);

//         // 4) Launch toward target
//         rb.isKinematic = false;
//         rb.linearVelocity = Vector3.zero;
//         rb.angularVelocity = Vector3.zero;

//         // compute launch direction (from neck midpoint)
//         Vector3 launchDir = (bangTarget - transform.position).normalized;
//         // add upward component for arc
//         Vector3 impulse = (launchDir + Vector3.up * bangUpwards).normalized * bangForce;

//         rb.AddForce(impulse, ForceMode.Impulse);

//         // 5) Wait until near target OR timeout
//         float timer = 0f;
//         while (timer < bangTimeout)
//         {
//             timer += Time.deltaTime;
//             float dist = Vector3.Distance(transform.position, bangTarget);
//             if (dist <= stopDistance && rb.linearVelocity.magnitude < 0.5f)
//             {
//                 break;
//             }
//             yield return null;
//         }

//         // 6) Re-enable collisions with player
//         if (playerColliders != null && headCollider != null)
//         {
//             foreach (var c in playerColliders)
//             {
//                 if (c != headCollider) Physics.IgnoreCollision(headCollider, c, false);
//             }
//         }

//         // small settle time
//         yield return new WaitForSeconds(0.05f);

//         // 7) ensure flags reset and resume idle following
//         isBanging = false;
//     }

//     #region Debug drawing
//     void DebugDrawCircle(Vector3 center, float radius, Color color)
//     {
//         int segments = 32;
//         float angleStep = Mathf.PI * 2f / segments;
//         Vector3 prev = center + new Vector3(Mathf.Cos(0), 0, Mathf.Sin(0)) * radius;
//         for (int i = 1; i <= segments; i++)
//         {
//             float angle = angleStep * i;
//             Vector3 next = center + new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius;
//             Debug.DrawLine(prev, next, color);
//             prev = next;
//         }
//     }
//     #endregion
// }










// {
//     [Header("References")]
//     public Transform playerBody;  // Player root
//     public Transform neckPoint;   // Midpoint before going to random spot

//     [Header("Settings")]
//     public float neckLength = 1.5f;
//     public float followSpeed = 8f;
//     public float bangForce = 8f;
//     public float bangDuration = 0.25f; // fast
//     public int debugLogInterval = 20;

//     private Rigidbody rb;
//     private Vector3 bangTarget;
//     private bool isBanging = false;
//     private float bangTimer = 0f;
//     private int frameCounter = 0;
//     private int bangPhase = 0; // 0=none, 1=to neck, 2=to random

//     void Start()
//     {
//         rb = GetComponent<Rigidbody>();
//     }

//     void Update()
//     {
//         DebugDrawCircle(playerBody.position, neckLength, Color.yellow);

//         // Trigger bang
//         if (Input.GetKeyDown(KeyCode.E) && !isBanging)
//         {
//             StartBang();
//         }

//         // Normal follow
//         if (!isBanging)
//         {
//             Vector3 toBody = playerBody.position - transform.position;
//             Vector3 desiredPos = playerBody.position - toBody.normalized * neckLength;
//             transform.position = Vector3.MoveTowards(transform.position, desiredPos, followSpeed * Time.deltaTime);
//         }

//         // Debug
//         frameCounter++;
//         if (frameCounter % debugLogInterval == 0)
//         {
//             Debug.Log($"[HEAD DEBUG] Dist={Vector3.Distance(transform.position, playerBody.position):F2}, Phase={bangPhase}, Vel={rb.linearVelocity.magnitude:F2}, Target={bangTarget}");
//         }
//     }

//     void FixedUpdate()
//     {
//         if (isBanging)
//         {
//             bangTimer += Time.fixedDeltaTime;

//             Vector3 dir = (bangTarget - transform.position).normalized;
//             rb.linearVelocity = dir * bangForce;

//             // Check if we reached current phase target
//             if (Vector3.Distance(transform.position, bangTarget) < 0.15f)
//             {
//                 if (bangPhase == 1) // Reached neck, go to random point
//                 {
//                     Vector2 randomCircle = Random.insideUnitCircle * (neckLength * 0.8f);
//                     bangTarget = playerBody.position + new Vector3(randomCircle.x, 0f, randomCircle.y);
//                     bangPhase = 2;
//                     bangTimer = 0f;
//                 }
//                 else if (bangPhase == 2) // Finished
//                 {
//                     isBanging = false;
//                     bangPhase = 0;
//                     bangTimer = 0f;
//                     rb.linearVelocity = Vector3.zero;
//                 }
//             }

//             // Safety timeout
//             if (bangTimer >= bangDuration && bangPhase == 2)
//             {
//                 isBanging = false;
//                 bangPhase = 0;
//                 bangTimer = 0f;
//                 rb.linearVelocity = Vector3.zero;
//             }
//         }
//     }

//     void StartBang()
//     {
//         isBanging = true;
//         bangPhase = 1; // First phase to neck
//         bangTimer = 0f;
//         //bangTarget = neckPoint.position;
//         bangTarget = neckPoint.position + neckPoint.up * 0.5f;

//     }

//     void DebugDrawCircle(Vector3 center, float radius, Color color)
//     {
//         int segments = 32;
//         float angleStep = Mathf.PI * 2f / segments;
//         Vector3 prevPoint = center + new Vector3(Mathf.Cos(0), 0, Mathf.Sin(0)) * radius;

//         for (int i = 1; i <= segments; i++)
//         {
//             float angle = angleStep * i;
//             Vector3 nextPoint = center + new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius;
//             Debug.DrawLine(prevPoint, nextPoint, color);
//             prevPoint = nextPoint;
//         }
//     }
// }



//ACTUALLY WORKING SCRIPT BELOWWWWWW~!!!!!!


// {
//     [Header("References")]
//     public Transform playerBody;  // Player root
//     public Transform neckPoint;   // Midpoint before going to random spot

//     [Header("Settings")]
//     public float neckLength = 1.5f;
//     public float followSpeed = 8f;
//     public float bangForce = 8f;
//     public float bangDuration = 0.25f; // fast
//     public int debugLogInterval = 20;

//     private Rigidbody rb;
//     private Vector3 bangTarget;
//     private bool isBanging = false;
//     private float bangTimer = 0f;
//     private int frameCounter = 0;
//     private int bangPhase = 0; // 0=none, 1=to neck, 2=to random

//     public float maxAngularSpeed = 10f; // tweak to taste


//     public Collider bodyCollider;   // assign in Inspector
//     private Collider headCollider;

//     void Start()
//     {
//         rb = GetComponent<Rigidbody>();
//         headCollider = GetComponent<Collider>();
//     }


//     void Update()
//     {
//         DebugDrawCircle(playerBody.position, neckLength, Color.yellow);

//         // Trigger bang
//         if (Input.GetKeyDown(KeyCode.E) && !isBanging)
//         {
//             StartBang();
//         }

//         // Normal follow
//         if (!isBanging)
//         {
//             Vector3 toBody = playerBody.position - transform.position;
//             Vector3 desiredPos = playerBody.position - toBody.normalized * neckLength;
//             transform.position = Vector3.MoveTowards(transform.position, desiredPos, followSpeed * Time.deltaTime);
//         }

//         // Debug
//         frameCounter++;
//         if (frameCounter % debugLogInterval == 0)
//         {
//             Debug.Log($"[HEAD DEBUG] Dist={Vector3.Distance(transform.position, playerBody.position):F2}, Phase={bangPhase}, Vel={rb.linearVelocity.magnitude:F2}, Target={bangTarget}");
//         }
//     }

//     void FixedUpdate()
// {



//         // Clamp angular speed
//     if (rb.angularVelocity.magnitude > maxAngularSpeed)
//     {
//         rb.angularVelocity = rb.angularVelocity.normalized * maxAngularSpeed;
//     }
//     if (isBanging)
//         {
//             bangTimer += Time.fixedDeltaTime;

//             Vector3 dir = (bangTarget - transform.position).normalized;
//             rb.linearVelocity = dir * bangForce;

//             // Master timeout for ANY phase
//             if (bangTimer > bangDuration * 3f) // give 3x time max
//             {
//                 Debug.LogWarning("[HEAD DEBUG] Master timeout reached, forcing EndBang()");
//                 EndBang();
//                 return;
//             }

//             // Check if we reached current phase target
//             if (Vector3.Distance(transform.position, bangTarget) < 0.15f)
//             {
//                 if (bangPhase == 1) // Reached neck, go to random point
//                 {
//                     // Re-enable collision here so it doesn't get stuck in body
//                     Physics.IgnoreCollision(headCollider, bodyCollider, false);

//                     Vector2 randomCircle = Random.insideUnitCircle * (neckLength * 0.8f);
//                     bangTarget = playerBody.position + new Vector3(randomCircle.x, 0f, randomCircle.y);
//                     bangPhase = 2;
//                     bangTimer = 0f;
//                 }
//                 else if (bangPhase == 2) // Finished
//                 {
//                     EndBang();
//                 }
//             }

//             // Phase 2 timeout
//             if (bangTimer >= bangDuration && bangPhase == 2)
//             {
//                 EndBang();
//             }
//         }
// }


//     void StartBang()
//     {
//         // Ignore collision with body while moving
//         Physics.IgnoreCollision(headCollider, bodyCollider, true);
//         Debug.Log("Bsnging now");
//         isBanging = true;
//         bangPhase = 1;
//         bangTimer = 0f;
//         bangTarget = neckPoint.position;
//     }

//     void EndBang()
//     {
//         isBanging = false;
//         bangPhase = 0;
//         bangTimer = 0f;
//         rb.linearVelocity = Vector3.zero;

//         // Re-enable collision
//         Physics.IgnoreCollision(headCollider, bodyCollider, false);
//     }


//     void DebugDrawCircle(Vector3 center, float radius, Color color)
//     {
//         int segments = 32;
//         float angleStep = Mathf.PI * 2f / segments;
//         Vector3 prevPoint = center + new Vector3(Mathf.Cos(0), 0, Mathf.Sin(0)) * radius;

//         for (int i = 1; i <= segments; i++)
//         {
//             float angle = angleStep * i;
//             Vector3 nextPoint = center + new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius;
//             Debug.DrawLine(prevPoint, nextPoint, color);
//             prevPoint = nextPoint;
//         }
//     }
// }







{
    [Header("References")]
    public Transform playerBody;  // Player root
    public Transform neckPoint;   // Midpoint before going to random spot

    [Header("Settings")]
    public float neckLength = 1.5f;
    public float followSpeed = 8f;
    public float bangForce = 8f;
    public float bangDuration = 0.25f; // fast
    public int debugLogInterval = 20;

    [Header("Bang Zone Settings")]
    public float innerRadius = 0.5f;  // no-bang zone under feet
    public float outerRadius = 1.5f;  // max bang distance

    public float maxAngularSpeed = 10f; // tweak to taste

    public Collider bodyCollider;   // assign in Inspector
    private Collider headCollider;

    private Rigidbody rb;
    private Vector3 bangTarget;
    private bool isBanging = false;
    private float bangTimer = 0f;
    private int frameCounter = 0;
    private int bangPhase = 0; // 0=none, 1=to neck, 2=to random

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        headCollider = GetComponent<Collider>();

            // PERMANENT ignore collision between body & head
        //if (bodyCollider != null && headCollider != null)
        //{
        //    Physics.IgnoreCollision(headCollider, bodyCollider, true);
        //}
    }

    void Update()
    {
        DebugDrawCircle(playerBody.position, outerRadius, Color.yellow);
        DebugDrawCircle(playerBody.position, innerRadius, Color.red);

        Physics.IgnoreCollision(headCollider, bodyCollider, true);

        // if (Vector3.Distance(transform.position, playerBody.position) < innerRadius)
        //     {
        //         Physics.IgnoreCollision(headCollider, bodyCollider, true);
        //     }
        // else
        //     {
        //         Physics.IgnoreCollision(headCollider, bodyCollider, false);
        //     }


        // Trigger bang
        if (Input.GetKeyDown(KeyCode.E) && !isBanging)
        {
            StartBang();
        }

        // Normal follow
        if (!isBanging)
        {
            Vector3 toBody = playerBody.position - transform.position;
            Vector3 desiredPos = playerBody.position - toBody.normalized * neckLength;
            transform.position = Vector3.MoveTowards(transform.position, desiredPos, followSpeed * Time.deltaTime);
        }

        // Debug
        frameCounter++;
        if (frameCounter % debugLogInterval == 0)
        {
            Debug.Log($"[HEAD DEBUG] Dist={Vector3.Distance(transform.position, playerBody.position):F2}, Phase={bangPhase}, Vel={rb.linearVelocity.magnitude:F2}, Target={bangTarget}");
        }
    }

    void FixedUpdate()
    {
        // Clamp angular speed
        if (rb.angularVelocity.magnitude > maxAngularSpeed)
        {
            rb.angularVelocity = rb.angularVelocity.normalized * maxAngularSpeed;
        }

        if (isBanging)
        {
            bangTimer += Time.fixedDeltaTime;

            Vector3 dir = (bangTarget - transform.position).normalized;
            rb.linearVelocity = dir * bangForce;

            // Master timeout for ANY phase
            if (bangTimer > bangDuration * 10f) // give 3x time max
            {
                Debug.LogWarning("[HEAD DEBUG] Master timeout reached, forcing EndBang()");
                EndBang();
                return;
            }

            // Check if we reached current phase target
            if (Vector3.Distance(transform.position, bangTarget) < 0.3f)
            {
                rb.linearVelocity = Vector3.zero;
                if (bangPhase == 1) // Reached neck, go to random point in outer ring
                {
                    // Re-enable collision here so it doesn't get stuck in body
                    //Physics.IgnoreCollision(headCollider, bodyCollider, false);

                    bangTarget = GetRandomOuterRingPoint();
                    bangPhase = 2;
                    bangTimer = 0f;
                }
                else if (bangPhase == 2)
                {
                    bangTarget = playerBody.position;
                    bangPhase = 3;
                    bangTimer = 0f;
                }
                else if (bangPhase == 3) // Finished
                {
                    EndBang();
                }
            }

            // // Phase 2 timeout
            // if (bangTimer >= bangDuration *3 && bangPhase == 2)
            // {
            //     EndBang();
            // }
        }
    }

    void StartBang()
    {
        // Ignore collision with body while moving
        Physics.IgnoreCollision(headCollider, bodyCollider, true);
        Debug.Log("Banging now");
        isBanging = true;
        bangPhase = 1;
        bangTimer = 0f;
        bangTarget = neckPoint.position;
    }

    void EndBang()
    {
        isBanging = false;
        bangPhase = 0;
        bangTimer = 0f;
        rb.linearVelocity = Vector3.zero;

        // Re-enable collision
        //Physics.IgnoreCollision(headCollider, bodyCollider, false);
    }

    Vector3 GetRandomOuterRingPoint()
    {
        Vector2 randomCircle;
        // Keep looping until we get a point outside innerRadius but inside outerRadius
        do
        {
            randomCircle = Random.insideUnitCircle * outerRadius;
        }
        while (randomCircle.magnitude < innerRadius);

        return playerBody.position + new Vector3(randomCircle.x, 0f, randomCircle.y);
    }

    void DebugDrawCircle(Vector3 center, float radius, Color color)
    {
        int segments = 32;
        float angleStep = Mathf.PI * 2f / segments;
        Vector3 prevPoint = center + new Vector3(Mathf.Cos(0), 0, Mathf.Sin(0)) * radius;

        for (int i = 1; i <= segments; i++)
        {
            float angle = angleStep * i;
            Vector3 nextPoint = center + new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius;
            Debug.DrawLine(prevPoint, nextPoint, color);
            prevPoint = nextPoint;
        }
    }
}
