
using UnityEngine;
using System.Collections.Generic;

public enum InteractionType { Fun, Work, Neutral }

public class InteractionManager : MonoBehaviour
{
    public static InteractionManager Instance;

    private int totalInteractions;
    private Dictionary<InteractionType, int> interactionCounts = new();

    public delegate void InteractionEvent();
    public event InteractionEvent OnThreeInteractions;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        foreach (InteractionType type in System.Enum.GetValues(typeof(InteractionType)))
        {
            interactionCounts[type] = 0;
        }
    }

    public void RegisterInteraction(InteractionType type)
    {
        totalInteractions++;
        interactionCounts[type]++;

        Debug.Log($"Interaction registered: {type}, Total: {totalInteractions}");

        if (totalInteractions == 3)
        {
            OnThreeInteractions?.Invoke();
        }
    }

    public int GetCount(InteractionType type) => interactionCounts[type];
    public int GetTotalCount() => totalInteractions;
}
