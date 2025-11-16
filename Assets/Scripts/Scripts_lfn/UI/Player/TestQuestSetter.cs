using UnityEngine;

public class TestQuestSetter : MonoBehaviour
{
    public QuestUIController questUI;

    void Start()
    {
        // 模拟设置一个任务
        if (questUI != null)
        {
            questUI.SetQuest(
                "当前任务：进入山门",
                "前往寺庙山门，与守门人对话，了解如何取得进入主殿的资格。"
            );

            // 如果你以后有进度
            // questUI.SetProgress("0/3");
        }
    }
}