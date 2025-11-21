using UnityEngine;
using UnityEngine.Video;

public class remote_tv_script : MonoBehaviour

{
    public VideoPlayer videoPlayer;
    public VideoClip[] channels;
    private int currentChannel = 0;

    public Transform buttonTransform;
    private Vector3 originalButtonPos;
    private bool isNear = false;

    void Start()
    {
        originalButtonPos = buttonTransform.localPosition;
        if (channels.Length > 0)
        {
            videoPlayer.clip = channels[0];
            videoPlayer.Play();
        }
    }

    void Update()
    {
        Debug.Log("isNear= "+ isNear);
        if (isNear && Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Q))
        //if (Input.GetKeyDown(KeyCode.Q))
        {
            PressButton();
            NextChannel();
        }
    }

    void NextChannel()
    {
        currentChannel = (currentChannel + 1) % channels.Length;
        videoPlayer.clip = channels[currentChannel];
        videoPlayer.Play();
    }

    void PressButton()
    {
        // Animate button press down
        buttonTransform.localPosition = originalButtonPos + new Vector3(0, -0.05f, 0);
        Invoke("ReleaseButton", 0.5f); // pop back up after short delay
    }

    void ReleaseButton()
    {
        buttonTransform.localPosition = originalButtonPos;
    }

    // Use a trigger collider on remote or button for this
   
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Ontrigger enter");
        if (other.gameObject.CompareTag("Player") || other.transform.root.CompareTag("Player"))
        {
            isNear = true;
            Debug.Log("Player found");
        }
        else
        {
            Debug.Log("Player NOT found");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            isNear = false;
    }
}
