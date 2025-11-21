using UnityEngine;

using UnityEngine.UI;

public class CrosshairController : MonoBehaviour
{
    public RectTransform crosshair;   // UI crosshair object
    public Camera mainCamera;

    void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        // Hide OS cursor so only crosshair shows
        //Cursor.visible = false;
        //Cursor.lockState = CursorLockMode.Confined;
        Cursor.lockState = CursorLockMode.Locked;
        //Cursor.lockState = true;
    }

    void Update()
    {
        // Move crosshair to mouse position
        crosshair.position = Input.mousePosition;




    }
}
