using UnityEngine;

public class mouse_facr : MonoBehaviour
{
    [Tooltip("Distance to raycast from mouse to world")]
    public float raycastDistance = 100f;

    [Tooltip("How fast the rotation happens")]
    public float rotationSpeed = 10f;

    void Update()
    {
        RotateCharacter();
    }

    void RotateCharacter()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hitInfo, raycastDistance))
        {
            Vector3 targetPos = hitInfo.point;
            Vector3 direction = targetPos - transform.position;
            direction.y = 0; // Keep only horizontal rotation

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
            }
        }
    }
}
