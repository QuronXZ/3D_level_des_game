using UnityEngine;

public class Laptop_script : MonoBehaviour
{
    public GameObject notificationUI; // Assign a UI element in Inspector
    public GameObject normalCharacter;
    public GameObject smallCharacter;
    public float shrinkDuration = 1f;

    private bool canUseLaptop = false;

    void Start()
    {
        if (notificationUI) notificationUI.SetActive(false);
        InteractionManager.Instance.OnThreeInteractions += TriggerNotification;
    }

    public void TriggerNotification()
    {
        if (notificationUI) notificationUI.SetActive(true);
        canUseLaptop = true;
    }

    public void UseLaptop()
    {
        if (!canUseLaptop) return;

        if (notificationUI) notificationUI.SetActive(false);
        StartCoroutine(ShrinkTransition());
    }

    private System.Collections.IEnumerator ShrinkTransition()
    {
        normalCharacter.SetActive(true);
        smallCharacter.SetActive(false);

        Vector3 startScale = normalCharacter.transform.localScale;
        Vector3 endScale = smallCharacter.transform.localScale;

        float elapsed = 0f;
        while (elapsed < shrinkDuration)
        {
            float t = elapsed / shrinkDuration;
            normalCharacter.transform.localScale = Vector3.Lerp(startScale, endScale, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Finish transition
        normalCharacter.SetActive(false);
        smallCharacter.SetActive(true);
    }
}
