using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class camera_tps : MonoBehaviour

{

    public GameObject debugtransform;
    public float mouseSensitivity = 150f;
    public LayerMask aimcolliderLayerMask = new LayerMask();
    public TextMeshProUGUI hitObjectNameText;



/*    private Transform highlight;
    private Transform selection;
    //private RaycastHit raycastHit;
    public Color highlightColor;
    public float line_width;*/

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = true;
    }

    void Update()
    {
   

        // Rotate the player horizontally
        //player.Rotate(Vector3.up * mouseX);
        Vector2 screencentrePoint = new Vector2(Screen.width / 2f, Screen.height / 2f);
        Ray raye= Camera.main.ScreenPointToRay(screencentrePoint);
        if(Physics.Raycast(raye, out RaycastHit raycastHit, 999f, aimcolliderLayerMask))
        {
            debugtransform.transform.position = raycastHit.point;
           
            hitObjectNameText.text = raycastHit.collider.gameObject.name;
           
        }
        else
        {
            hitObjectNameText.text = "No obj hit";
        }

        //if (!EventSystem.current.IsPointerOverGameObject() && Physics.Raycast(ray, out raycastHit)) //Make sure you have EventSystem in the hierarchy before using EventSystem
   /*     if ( Physics.Raycast(raye, out raycastHit)) //Make sure you have EventSystem in the hierarchy before using EventSystem

            {
                highlight = raycastHit.transform;
            if (highlight.CompareTag("Selectable")) //&& highlight != selection)
            {
                if (highlight.gameObject.GetComponent<Outline>() != null)
                {
                    
                    Debug.Log("Inside commentas");
                    highlight.gameObject.GetComponent<Outline>().enabled = true;
                    highlight.gameObject.GetComponent<Outline>().OutlineColor = highlightColor;//Color.magenta;
                    highlight.gameObject.GetComponent<Outline>().OutlineWidth = line_width;//7.0f;
                }
                else
                {
                    Debug.Log("Inside else");
                    Outline outline = highlight.gameObject.AddComponent<Outline>();
                    outline.enabled = true;
                    highlight.gameObject.GetComponent<Outline>().OutlineColor = highlightColor;//Color.magenta;
                    highlight.gameObject.GetComponent<Outline>().OutlineWidth = line_width;//7.0f;
                }
            }
            else
            {
                highlight = null;
            }
        }*/

    }
}
