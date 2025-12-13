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

    private const string EndToken = "END";

    private void Awake()
    {
        Instance = this;
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    public void LoadDialogue(Dictionary<string, DialogueLine> loadedLines, string startId)
    {
        lines = loadedLines;
        StartDialogue(startId);
    }

    public void StartDialogue(string startId)
    {
        if (dialoguePanel == null)
        {
            Debug.LogError("[DialogueManager] dialoguePanel 未绑定。");
            return;
        }

        dialoguePanel.SetActive(true);
        ShowLine(startId);
        // TODO: 禁用玩家移动
    }

    void ShowLine(string id)
    {
        // 允许用 END 结束对话
        if (string.IsNullOrWhiteSpace(id) || id == EndToken)
        {
            EndDialogue();
            return;
        }

        if (lines == null || !lines.ContainsKey(id))
        {
            Debug.LogWarning($"[DialogueManager] 找不到对话ID：{id}，将结束对话。");
            EndDialogue();
            return;
        }

        currentLine = lines[id];

        // 基础UI
        if (nameText != null) nameText.text = currentLine.speaker;
        // TODO: 根据 currentLine.portrait 换头像（portraitImage.sprite = ...）
        // TODO: 播放对应 animTrigger / audio

        ClearChoices();

        // 开始打字
        StopTypingIfAny();
        typingCoroutine = StartCoroutine(TypeLine(currentLine.text));
    }

    IEnumerator TypeLine(string text)
    {
        isTyping = true;
        lineFullyShown = false;

        if (contentText != null)
            contentText.text = "";

        if (string.IsNullOrEmpty(text))
            text = "";

        foreach (char c in text)
        {
            if (contentText != null)
                contentText.text += c;

            yield return new WaitForSeconds(typeSpeed);
        }

        isTyping = false;
        lineFullyShown = true;

        // ✅ 打字自然结束后，渲染选项（关键）
        RenderChoicesIfAny();
    }

    void RenderChoicesIfAny()
    {
        Debug.Log($"[Choices] called. id={currentLine?.id}, count={(currentLine?.choices==null?0:currentLine.choices.Count)}, prefabNull={choiceButtonPrefab==null}, containerNull={choicesContainer==null}");

        ClearChoices();

        if (currentLine == null) return;
        if (currentLine.choices == null || currentLine.choices.Count == 0) return;

        if (choiceButtonPrefab == null || choicesContainer == null)
        {
            Debug.LogError("[DialogueManager] choiceButtonPrefab 或 choicesContainer 未绑定，无法生成选项按钮。");
            return;
        }

        foreach (var kvp in currentLine.choices)
        {
            string targetId = kvp.Key != null ? kvp.Key.Trim() : "";
            string choiceText = kvp.Value != null ? kvp.Value.Trim() : "";

            if (string.IsNullOrEmpty(targetId))
                continue;

            var btn = Instantiate(choiceButtonPrefab, choicesContainer);
            Debug.Log("[Choices] instantiated one button");


            var tmp = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (tmp != null) tmp.text = choiceText;

            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => OnChoiceSelected(targetId));
        }
    }

    void ClearChoices()
    {
        if (choicesContainer == null) return;

        foreach (Transform child in choicesContainer)
        {
            if (child != null)
                Destroy(child.gameObject);
        }
    }

    void StopTypingIfAny()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }
        isTyping = false;
    }

    void OnChoiceSelected(string targetId)
    {
        ShowLine(targetId);
    }

    void EndDialogue()
    {
        StopTypingIfAny();
        ClearChoices();

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        // TODO: 恢复玩家移动
    }

    private void Update()
    {
        if (dialoguePanel == null || !dialoguePanel.activeSelf) return;

        // 键位待定，这里示例用 Space
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (currentLine == null) return;

            if (isTyping)
            {
                // ✅ 跳过打字：必须同时生成选项（关键修复点）
                StopTypingIfAny();

                if (contentText != null)
                    contentText.text = currentLine.text;

                lineFullyShown = true;

                RenderChoicesIfAny();
            }
            else
            {
                // 如果有选项，Space 不推进（等玩家点按钮）
                if (currentLine.choices != null && currentLine.choices.Count > 0)
                    return;

                // 没有选项 → 进入下一句/结束
                if (string.IsNullOrEmpty(currentLine.nextId) || currentLine.nextId == EndToken)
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
