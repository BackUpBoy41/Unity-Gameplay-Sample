using UnityEngine;
using System.Collections.Generic;

public enum QuestState
{
    NotStarted,
    InProgress,
    Completed
}

public class QuestManager : MonoBehaviour
{
    [field: SerializeField]
    public QuestState State { get; private set; }

    [field: SerializeField]
    public int GivenApples { get; private set; }

    [SerializeField] private int requiredApples = 5;

    public int RequiredApples => requiredApples;

    private HashSet<string> collectedApples = new HashSet<string>();

    public void RegisterCollectedApple(string guid)
    {
        collectedApples.Add(guid);
    }

    public bool IsAppleCollected(string guid)
    {
        return collectedApples.Contains(guid);
    }

    public void StartQuest()
    {
        if (State != QuestState.NotStarted)
            return;

        State = QuestState.InProgress;
    }

    public void UpdateProgress(int quantity)
    {
        if (State != QuestState.InProgress || quantity <= 0)
            return;

        GivenApples += quantity;

        if (GivenApples >= requiredApples)
        {
            State = QuestState.Completed;
        }
    }
}