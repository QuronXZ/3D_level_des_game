using UnityEngine;

public class antennae_script : MonoBehaviour
{
    public GameObject tvObject;  // Assign TV in inspector

    private tv_control tvControl;
    private static antennae_script activeAntenna = null;

    private bool isSelected = false;
    private float currentZRotation = 0f;

    // New variables
    private int triesNeeded;          // Random from 4 to 9
    private int triesCount = 0;       // Tracks how many times Q/E pressed
    private float signalAngle = 0f;   // Angle at which signal is found
    private bool signalFound = false;

    void Start()
    {
        tvControl = tvObject.GetComponent<tv_control>();
    }

    void Update()
    {
        if (!isSelected) return;
      
            // Rotate Left (Q)
            if (Input.GetKeyDown(KeyCode.Q))
            {
                RotateAntenna(10f);
            }

            // Rotate Right (E)
            if (Input.GetKeyDown(KeyCode.E))
            {
                RotateAntenna(-10f);
            }
       

      
    }


    void OnObjectSelected(string objectName)
    {
        if (objectName == this.gameObject.name)
        {
            // Deselect previous if any
            if (activeAntenna != null && activeAntenna != this)
            {
                activeAntenna.isSelected = false;
            }

            activeAntenna = this;
            isSelected = true;

            triesNeeded = Random.Range(4, 10);
            triesCount = 0;
            signalFound = false;

            Debug.Log("Selected antenna: " + name);
        }
    }

    /*    void OnObjectSelected(string objectName)
        {
            Debug.Log("obj_name= "+ objectName);
            if (objectName == this.gameObject.name)
            {
                isSelected = true;
                Debug.Log("text gotten");
                // Random tries needed between 4 and 9
                triesNeeded = Random.Range(4, 10);
                Debug.Log("Tries needed for signal: " + triesNeeded);
            }
            else
            {
                isSelected = false;
            }
        }*/
    /*   void OnObjectUnSelected(string objectName)
       {
           Debug.Log("obj_name= " + objectName);
           if (objectName == this.gameObject.name)
           {
               isSelected = false;
           }
       }*/

    void OnObjectUnSelected(string objectName)
    {
        if (objectName == this.gameObject.name)
        {
            isSelected = false;

            if (activeAntenna == this)
                activeAntenna = null;

            Debug.Log("Unselected antenna: " + name);
        }
    }


    void RotateAntenna(float amount)
    {
        currentZRotation += amount;

        // Apply rotation only on Z axis
        Vector3 newRotation = transform.localEulerAngles;
        newRotation.z = currentZRotation;
        transform.localEulerAngles = newRotation;

        Debug.Log("Antenna rotated: " + currentZRotation);

        // Count presses
        triesCount++;

        // 🔥 If enough tries → determine the signal angle
        if (!signalFound && triesCount >= triesNeeded)
        {
            signalFound = true;
            signalAngle = currentZRotation;   // Save sweet spot
            Debug.Log("Signal found at angle: " + signalAngle);

            tvControl.change_channel();       // Change TV channel
            return;
        }

        // 🔁 After signal found: check direction crossing
        if (signalFound)
        {
            // If player rotates backwards past the sweet spot → change back
            if (currentZRotation < signalAngle - 10f) // threshold to avoid jitter
            {
                Debug.Log("Moved before signal → switching back!");
                tvControl.change_channel();
            }

            // If player rotates forward past the sweet spot → switch again
            if (currentZRotation > signalAngle + 10f)
            {
                Debug.Log("Moved ahead of signal → switching again!");
                tvControl.change_channel();
            }
        }



        // Check if rotated 30 degrees to the left
        /*        if (currentZRotation <= -30f)
                {
                    Debug.Log("Signal locked → changing channel");
                    tvControl.change_channel();
                }*/
    }
}
