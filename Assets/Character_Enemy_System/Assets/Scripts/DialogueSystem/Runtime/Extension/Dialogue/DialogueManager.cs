using System;
using System.Collections;
using System.Collections.Generic;
using DialogueSystem;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] private GameObject dialoguePanel;

    [SerializeField] private Text dialogueContent;
    [SerializeField] private Text speakerName;
    [SerializeField] private Image speakerAvatar;

    // 【新增】选项容器
    [SerializeField] private Transform optionsListParent;

    // ============================================
    // 【新增】自定义UI接口
    // ============================================
    [Header("UI 美化设置")]
    [Tooltip("拖入你想要的选项按钮背景图片")]
    [SerializeField] private Sprite optionButtonBg; // <--- 新加的接口

    private void Awake()
    {
        // 如果没有手动赋值，尝试自动查找
        if (optionsListParent == null)
        {
            optionsListParent = dialoguePanel.transform.Find("DialogueContent/OptionsList");
        }
    }

    /// <summary>
    /// 开始对话，显示对话UI
    /// </summary>
    public void StartDialogue()
    {
        EnsureEventSystem();
        dialoguePanel.SetActive(true);
    }

    /// <summary>
    /// 结束对话，关闭对话UI
    /// </summary>
    public void EndDialogue()
    {
        dialoguePanel.SetActive(false);
    }

    /// <summary>
    /// 更新对话信息
    /// </summary>
    public void UpdateDialogueInfo(string content, string name, Sprite avatar)
    {
        dialogueContent.text = content;
        if (name != string.Empty)
        {
            speakerName.text = name;
        }
        if (avatar != null && speakerAvatar != null)
        {
            speakerAvatar.sprite = avatar;
        }
    }

    // ============================================
    // 【新增】任务选项相关方法
    // ============================================

    /// <summary>
    /// 生成任务选项按钮
    /// </summary>
    public void GenerateQuestOptions(List<string> options, QuestAcceptNode node)
    {
        ClearOptions();
        EnsureEventSystem();

        if (options.Count > 0)
        {
            CreateOptionButton(options[0], () =>
            {
                node.OnAcceptQuest();
            });
        }

        if (options.Count > 1)
        {
            CreateOptionButton(options[1], () =>
            {
                node.OnDeclineQuest();
            });
        }
    }

    public void QuestChoiceStop(QuestAcceptNode node)
    {
        ClearOptions();
    }

    // ============================================
    // 分支对话选项相关方法
    // ============================================

    /// <summary>
    /// 对于多分支对话，生成分支选项
    /// </summary>
    public void GenerateOptions(List<string> optionsList, BranchDialogue branchDialogue)
    {
        EnsureEventSystem();
        for (int i = 1; i <= optionsList.Count; i++)
        {
            // 为了让按钮排列更好看，这里保留了你的计算逻辑，但建议后续使用VerticalLayoutGroup组件自动排列
            float offset = 400 / (optionsList.Count + 1);
            float rectPositionY = 200 - (i * offset);
            GenerateButton(i, rectPositionY, optionsList, branchDialogue);
        }
    }

    /// <summary>
    /// 生成多分支对话选项的按键
    /// </summary>
    public void GenerateButton(int index, float rectPositionY, List<string> optionsList, BranchDialogue branchDialogue)
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        DefaultControls.Resources uiResources = new DefaultControls.Resources();
        GameObject optionGameObject = DefaultControls.CreateButton(uiResources);

        // --- 【新增逻辑开始】替换背景图片 ---
        if (optionButtonBg != null)
        {
            Image btnImage = optionGameObject.GetComponent<Image>();
            if (btnImage != null)
            {
                btnImage.sprite = optionButtonBg;
                btnImage.type = Image.Type.Sliced; // 设置为九宫格切片模式，防止拉伸变形
                btnImage.color = Color.white; // 重置颜色为白色，保证显示图片原色
            }
        }
        // --- 【新增逻辑结束】 ---

        // 设置父物体
        if (optionsListParent != null)
        {
            optionGameObject.transform.SetParent(optionsListParent);
        }
        else
        {
            optionGameObject.transform.SetParent(dialoguePanel.transform.Find("DialogueContent/OptionsList"));
        }

        optionGameObject.name = "Option" + index;

        RectTransform rectTransform = optionGameObject.GetComponent<RectTransform>();
        rectTransform.localScale = Vector3.one;
        rectTransform.sizeDelta = new Vector2(300, 100);
        rectTransform.anchoredPosition = new Vector2(0, rectPositionY);

        Button optionButton = optionGameObject.GetComponent<Button>();
        optionButton.onClick.AddListener(() =>
        {
            ReturnNextDialogue(index, branchDialogue);
        });

        Text optionContent = optionGameObject.transform.Find("Text (Legacy)").GetComponent<Text>();
        optionContent.text = optionsList[index - 1];
        optionContent.fontStyle = FontStyle.Bold;
        optionContent.fontSize = 30;
    }

    private void ReturnNextDialogue(int index, BranchDialogue branchDialogue)
    {
        branchDialogue.nextDialogueStarted = true;
        branchDialogue.nextDialogueIndex = index - 1;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void SelectedStop(BranchDialogue branchDialogue)
    {
        branchDialogue.nextDialogueStarted = false;
        ClearOptions();
    }

    // ============================================
    // 【新增】辅助方法
    // ============================================

    /// <summary>
    /// 清除所有选项按钮
    /// </summary>
    private void ClearOptions()
    {
        if (optionsListParent == null)
        {
            optionsListParent = dialoguePanel.transform.Find("DialogueContent/OptionsList");
        }

        if (optionsListParent != null)
        {
            Button[] optionButtons = optionsListParent.GetComponentsInChildren<Button>();
            foreach (Button optionButton in optionButtons)
            {
                Destroy(optionButton.gameObject);
            }
        }
    }

    /// <summary>
    /// 创建一个选项按钮
    /// </summary>
    private void CreateOptionButton(string text, System.Action onClick)
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        DefaultControls.Resources uiResources = new DefaultControls.Resources();
        GameObject buttonObj = DefaultControls.CreateButton(uiResources);

        // --- 【新增逻辑开始】任务选项也同步应用背景 ---
        if (optionButtonBg != null)
        {
            Image btnImage = buttonObj.GetComponent<Image>();
            if (btnImage != null)
            {
                btnImage.sprite = optionButtonBg;
                btnImage.type = Image.Type.Sliced;
                btnImage.color = Color.white;
            }
        }
        // --- 【新增逻辑结束】 ---

        if (optionsListParent != null)
        {
            buttonObj.transform.SetParent(optionsListParent);
        }
        else
        {
            buttonObj.transform.SetParent(dialoguePanel.transform.Find("DialogueContent/OptionsList"));
        }

        buttonObj.name = "OptionButton_" + text;

        RectTransform rectTransform = buttonObj.GetComponent<RectTransform>();
        rectTransform.localScale = Vector3.one;
        rectTransform.sizeDelta = new Vector2(300, 80);

        Button button = buttonObj.GetComponent<Button>();
        button.onClick.AddListener(() =>
        {
            onClick?.Invoke();
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        });

        Text buttonText = buttonObj.transform.Find("Text (Legacy)").GetComponent<Text>();
        buttonText.text = text;
        buttonText.fontStyle = FontStyle.Bold;
        buttonText.fontSize = 28;
    }

    private void EnsureEventSystem()
    {
        if (EventSystem.current != null)
        {
            return;
        }

        GameObject eventSystemObj = new GameObject("EventSystem");
        eventSystemObj.AddComponent<EventSystem>();
        eventSystemObj.AddComponent<InputSystemUIInputModule>();
    }
}
