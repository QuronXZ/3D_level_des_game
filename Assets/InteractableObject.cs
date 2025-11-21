
using UnityEngine;
using UnityEngine.UI;

public class InteractableObject : MonoBehaviour
{
    public InteractionType interactionType;
    [TextArea] public string interactionMessage;

    public GameObject messageUI; // Assign a text UI prefab or panel
    public Text messageText;

    private bool isNear = false;

    void Update()
    {
        if (isNear && Input.GetKeyDown(KeyCode.E))
        {
            ShowMessage();
            InteractionManager.Instance.RegisterInteraction(interactionType);
        }
    }

    void ShowMessage()
    {
        if (messageUI && messageText)
        {
            messageText.text = interactionMessage;
            messageUI.SetActive(true);
            CancelInvoke(nameof(HideMessage));
            Invoke(nameof(HideMessage), 2f);
        }
    }

    void HideMessage()
    {
        if (messageUI) messageUI.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) isNear = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) isNear = false;
    }
}
