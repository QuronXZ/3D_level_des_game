using UnityEngine;

public class HeadDangling : MonoBehaviour
{
    public Transform neckAnchor;
    public GameObject skinnedHead;      // Original skinned head mesh
    public GameObject dummyHead;        // Fake Rigidbody head

    public float springForce = 50f;
    public float damping = 5f;
    public float maxStretch = 0.3f;

    private SpringJoint springJoint;
    private Rigidbody dummyRb;

    private bool isDangling = false;
    private Vector3 dummyStartLocalPos;
    private Quaternion dummyStartLocalRot;

    void Start()
    {
        dummyRb = dummyHead.GetComponent<Rigidbody>();
        dummyRb.isKinematic = true;
        dummyHead.SetActive(false);

        dummyStartLocalPos = dummyHead.transform.localPosition;
        dummyStartLocalRot = dummyHead.transform.localRotation;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (!isDangling)
                EnableDangle();
            else
                DisableDangle();
        }
    }

    void EnableDangle()
    {
        isDangling = true;
        skinnedHead.SetActive(false);
        dummyHead.SetActive(true);

        dummyRb.isKinematic = false;
        dummyRb.useGravity = true;

        springJoint = dummyHead.AddComponent<SpringJoint>();
        springJoint.connectedAnchor = neckAnchor.position;
        springJoint.autoConfigureConnectedAnchor = false;
        springJoint.spring = springForce;
        springJoint.damper = damping;
        springJoint.maxDistance = maxStretch;
    }

    void DisableDangle()
    {
        isDangling = false;

        if (springJoint != null)
            Destroy(springJoint);

        dummyRb.linearVelocity = Vector3.zero;
        dummyRb.angularVelocity = Vector3.zero;
        dummyRb.isKinematic = true;
        dummyHead.transform.localPosition = dummyStartLocalPos;
        dummyHead.transform.localRotation = dummyStartLocalRot;
        dummyHead.SetActive(false);

        skinnedHead.SetActive(true);
    }
}
