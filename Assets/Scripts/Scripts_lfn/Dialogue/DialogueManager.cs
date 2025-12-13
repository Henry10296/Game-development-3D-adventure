using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("UI")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI nameText;
    public Image portraitImage;
    public TextMeshProUGUI contentText;
    public Transform choicesContainer;
    public Button choiceButtonPrefab;

    [Header("Settings")]
    public float typeSpeed = 0.05f;

    // 内部状态
    Dictionary<string, DialogueLine> lines;
    DialogueLine currentLine;
    Coroutine typingCoroutine;
    bool isTyping;
    bool lineFullyShown;

    private void Awake()
    {
        Instance = this;
        dialoguePanel.SetActive(false);
    }

    public void LoadDialogue(Dictionary<string, DialogueLine> loadedLines, string startId)
    {
        lines = loadedLines;
        StartDialogue(startId);
    }

    public void StartDialogue(string startId)
    {
        dialoguePanel.SetActive(true);
        ShowLine(startId);
        // TODO: 禁用玩家移动
    }

    void ShowLine(string id)
    {
        if (!lines.ContainsKey(id))
        {
            EndDialogue();
            return;
        }

        currentLine = lines[id];
        nameText.text = currentLine.speaker;
        // TODO: 根据 currentLine.portrait 换头像
        // TODO: 播放对应 animTrigger / audio

        // 清空旧选项
        foreach (Transform child in choicesContainer)
            Destroy(child.gameObject);

        // 开始打字
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        typingCoroutine = StartCoroutine(TypeLine(currentLine.text));
    }

    IEnumerator TypeLine(string text)
    {
        isTyping = true;
        lineFullyShown = false;
        contentText.text = "";
        
        foreach (char c in text)
        {
            contentText.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }

        isTyping = false;
        lineFullyShown = true;

        // 如果有选项，生成按钮
        if (currentLine.choices != null && currentLine.choices.Count > 0)
        {
            foreach (var kvp in currentLine.choices)
            {
                string targetId = kvp.Key;
                string choiceText = kvp.Value;

                var btn = Instantiate(choiceButtonPrefab, choicesContainer);
                btn.GetComponentInChildren<TextMeshProUGUI>().text = choiceText;
                btn.onClick.AddListener(() => OnChoiceSelected(targetId));
            }
        }
    }

    void OnChoiceSelected(string targetId)
    {
        ShowLine(targetId);
    }

    void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        // TODO: 恢复玩家移动
    }

    private void Update()
    {
        if (!dialoguePanel.activeSelf) return;

        // 键位待定，这里示例用 Space
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isTyping)
            {
                // 跳过打字，瞬间显示完整
                if (typingCoroutine != null) StopCoroutine(typingCoroutine);
                contentText.text = currentLine.text;
                isTyping = false;
                lineFullyShown = true;
            }
            else if (lineFullyShown && (currentLine.choices == null || currentLine.choices.Count == 0))
            {
                // 没有选项 → 进入下一句
                if (string.IsNullOrEmpty(currentLine.nextId))
                {
                    EndDialogue();
                }
                else
                {
                    ShowLine(currentLine.nextId);
                }
            }
        }
    }
}
