using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class DialogueUI : MonoBehaviour,IDialogueUI
{
    [Header("UI References")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI speakerNameText;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private Image portraitImage;
    [SerializeField] private GameObject choicesPanel;
    [SerializeField] private Button choiceButtonPrefab;

    private float _typewriterSpeed = 0.05f;
    private Coroutine _typewriterCoroutine;
    private bool _isTyping;
    private string _fullText;
    private List<Button> _choiceButtons = new List<Button>();

    public bool IsTyping => _isTyping;

    private void Start()
    {
        GD_DialogueManager.Instance.RegisterUI(this);
        HideDialogue();
        HideChoices();
    }

    public void ShowDialogue(string speakerName, string text, Sprite portrait)
    {
        dialoguePanel.SetActive(true);
        speakerNameText.text = speakerName;
        
        if (portraitImage != null)
        {
            portraitImage.sprite = portrait;
            portraitImage.gameObject.SetActive(portrait != null);
        }

        _fullText = text;
        
        if (_typewriterCoroutine != null)
        {
            StopCoroutine(_typewriterCoroutine);
        }
        
        _typewriterCoroutine = StartCoroutine(TypewriterEffect());
    }

    public void HideDialogue()
    {
        dialoguePanel.SetActive(false);
        _isTyping = false;
    }

    public void ShowChoices(List<DialogueChoice> choices, System.Action<int> onChoiceSelected)
    {
        choicesPanel.SetActive(true);
        
        // 清理旧按钮
        foreach (var btn in _choiceButtons)
        {
            Destroy(btn.gameObject);
        }
        _choiceButtons.Clear();

        // 创建新按钮
        for (int i = 0; i < choices.Count; i++)
        {
            int index = i;
            Button btn = Instantiate(choiceButtonPrefab, choicesPanel.transform);
            btn.GetComponentInChildren<TextMeshProUGUI>().text = choices[i].text;
            btn.onClick.AddListener(() => onChoiceSelected(index));
            _choiceButtons.Add(btn);
        }
    }

    public void HideChoices()
    {
        choicesPanel.SetActive(false);
    }

    public void SetTypewriterSpeed(float speed)
    {
        _typewriterSpeed = speed;
    }

    public void CompleteTyping()
    {
        if (_isTyping)
        {
            if (_typewriterCoroutine != null)
            {
                StopCoroutine(_typewriterCoroutine);
            }
            dialogueText.text = _fullText;
            _isTyping = false;
        }
    }

    private IEnumerator TypewriterEffect()
    {
        _isTyping = true;
        dialogueText.text = "";
        
        foreach (char c in _fullText)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(_typewriterSpeed);
        }
        
        _isTyping = false;
    }
}
public interface IDialogueUI
{
    void ShowDialogue(string speakerName, string text, Sprite portrait);
    void HideDialogue();
    void ShowChoices(List<DialogueChoice> choices, System.Action<int> onChoiceSelected);
    void HideChoices();
    void SetTypewriterSpeed(float speed);
    bool IsTyping { get; }
    void CompleteTyping();
}