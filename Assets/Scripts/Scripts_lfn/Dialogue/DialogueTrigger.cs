/*using UnityEngine;
using System.Collections.Generic;

public class DialogueTrigger : MonoBehaviour
{
    public string dialogueFileName; // Inspector里填：Dialogue_Test（不要加.csv）
    public string startId;          // Inspector里填：D1

    bool hasTriggered;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;
        if (!other.CompareTag("Player")) return;

        hasTriggered = true;

        // 1. 先确认 DialogueManager 在不在
        if (DialogueManager.Instance == null)
        {
            Debug.LogError("[DialogueTrigger] DialogueManager.Instance 为 null！请确认场景里有 DialogueManager 物体，并且脚本启用。");
            return;
        }

        // 2. 读取 CSV
        TextAsset csv = Resources.Load<TextAsset>("Resources_lfn/Dialogue/" + dialogueFileName);


        if (csv == null)
        {
            Debug.LogError("[DialogueTrigger] 找不到对话文件：Resources/Dialogue/" + dialogueFileName + " （不要写扩展名 .csv）");
            return;
        }

        // 3. 解析
        Dictionary<string, DialogueLine> lines = SimpleCsvParser.Parse(csv.text);

        if (lines == null || lines.Count == 0)
        {
            Debug.LogError("[DialogueTrigger] 对话解析结果为空，检查 CSV 内容格式。");
            return;
        }

        // 4. 开始对话
        DialogueManager.Instance.LoadDialogue(lines, startId);
    }
}*/