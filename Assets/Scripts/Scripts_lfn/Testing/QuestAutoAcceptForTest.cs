using System.Collections;
using UnityEngine;

public class QuestAutoAcceptForTest : MonoBehaviour
{
    public Quest quest;

    private IEnumerator Start()
    {
        QuestManager.Instance.AcceptQuest(quest);
        yield return new WaitForSeconds(1f);
        QuestManager.Instance.UpdateObjective("1", "1", 1);
    }
}