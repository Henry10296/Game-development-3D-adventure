using UnityEngine;

public class QuestUIBinder : MonoBehaviour
{
    [Header("UI")]
    public QuestUIController questUI;

    [Header("Tracking")]
    public Quest questToTrack;
    public bool autoTrackActiveQuest = true;
    public bool clearOnTurnIn = false;

    private QuestInstance currentQuest;
    private bool isBound;

    private void OnEnable()
    {
        TryBind();
        RefreshFromActiveQuests();
    }

    private void OnDisable()
    {
        Unbind();
    }

    private void Update()
    {
        if (!isBound && QuestManager.Instance != null)
        {
            TryBind();
            RefreshFromActiveQuests();
        }
    }

    private void TryBind()
    {
        if (isBound || QuestManager.Instance == null)
            return;

        QuestManager.Instance.OnQuestAccepted += HandleQuestAccepted;
        QuestManager.Instance.OnObjectiveUpdated += HandleObjectiveUpdated;
        QuestManager.Instance.OnQuestCompleted += HandleQuestCompleted;
        isBound = true;
    }

    private void Unbind()
    {
        if (!isBound || QuestManager.Instance == null)
            return;

        QuestManager.Instance.OnQuestAccepted -= HandleQuestAccepted;
        QuestManager.Instance.OnObjectiveUpdated -= HandleObjectiveUpdated;
        QuestManager.Instance.OnQuestCompleted -= HandleQuestCompleted;
        isBound = false;
    }

    private void RefreshFromActiveQuests()
    {
        if (QuestManager.Instance == null)
            return;

        if (questToTrack != null)
        {
            currentQuest = QuestManager.Instance.GetQuestInstance(questToTrack);
        }
        else if (autoTrackActiveQuest && QuestManager.Instance.activeQuests.Count > 0)
        {
            currentQuest = QuestManager.Instance.activeQuests[
                QuestManager.Instance.activeQuests.Count - 1
            ];
        }

        if (currentQuest != null)
            UpdateAll(currentQuest);
    }

    private void HandleQuestAccepted(QuestInstance questInstance)
    {
        if (!ShouldTrack(questInstance))
            return;

        currentQuest = questInstance;
        UpdateAll(questInstance);
    }

    private void HandleObjectiveUpdated(QuestInstance questInstance, ObjectiveProgress progress)
    {
        if (!IsCurrent(questInstance))
            return;

        UpdateProgress(questInstance);
    }

    private void HandleQuestCompleted(QuestInstance questInstance)
    {
        if (!IsCurrent(questInstance))
            return;

        if (clearOnTurnIn)
        {
            ClearUI();
            return;
        }

        UpdateAll(questInstance);
    }

    private bool ShouldTrack(QuestInstance questInstance)
    {
        if (questInstance == null)
            return false;

        if (questToTrack != null)
            return questInstance.questTemplate == questToTrack;

        return autoTrackActiveQuest;
    }

    private bool IsCurrent(QuestInstance questInstance)
    {
        return questInstance != null && questInstance == currentQuest;
    }

    private void UpdateAll(QuestInstance questInstance)
    {
        if (questUI == null || questInstance == null)
            return;

        Quest quest = questInstance.questTemplate;
        questUI.SetQuest(quest.questName, quest.questDescription);
        UpdateProgress(questInstance);
    }

    private void UpdateProgress(QuestInstance questInstance)
    {
        if (questUI == null || questInstance == null)
            return;

        string progressText = BuildProgressText(questInstance);
        questUI.SetProgress(progressText);
    }

    private string BuildProgressText(QuestInstance questInstance)
    {
        if (questInstance.state == QuestState.Completed)
            return "Completed";

        int totalRequired = 0;
        int totalCurrent = 0;

        foreach (var progress in questInstance.objectiveProgress)
        {
            totalRequired += progress.requiredAmount;
            totalCurrent += Mathf.Min(progress.currentAmount, progress.requiredAmount);
        }

        if (totalRequired <= 0)
            return string.Empty;

        return $"{totalCurrent}/{totalRequired}";
    }

    private void ClearUI()
    {
        if (questUI == null)
            return;

        questUI.SetQuest(string.Empty, string.Empty);
        questUI.SetProgress(string.Empty);
    }
}
