using Unity.Cinemachine;
using UnityEngine;
using StarterAssets;
public class player_aim : MonoBehaviour
/*
{
    public Camera mainCamera;
    public LayerMask aimLayerMask;
    public float rotationSpeed = 15f;
    public float maxRayDistance = 1000f;

    void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    void Update()
    {
        if (mainCamera == null) return;

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        // Raycast into the world
        if (Physics.Raycast(ray, out hit, maxRayDistance, aimLayerMask))
        {
            Vector3 hitPoint = hit.point;

            // Direction from player to hit point
            Vector3 direction = hitPoint - transform.position;

            // Keep only horizontal rotation (TPS style)
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );
            }
        }
    }
}
*/



{
    private CinemachineVirtualCamera aim_Cam;

    private StarterAssetsInputs starter_ass_inputs;

    private void Awake()
    {
        starter_ass_inputs = GetComponent<StarterAssetsInputs>();
    }
    private void Update()
    {
        
    }
}