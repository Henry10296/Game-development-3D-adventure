using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


/// <summary>
/// 对话数据节点
/// </summary>
[System.Serializable]
public class DialogueNode
{
    public string id;
    public string speakerName;
    public Sprite speakerPortrait;
    [TextArea(3, 10)] public string text;
    public AudioConfig voiceClip;
    public float displayDuration = -1f; // -1 表示等待输入
    public List<DialogueChoice> choices; // 选项分支
    public string nextNodeId; // 下一个节点
    public UnityEvent onNodeStart;
    public UnityEvent onNodeEnd;
}

/// <summary>
/// 对话选项
/// </summary>
[System.Serializable]
public class DialogueChoice
{
    public string text;
    public string nextNodeId;
    public UnityEvent onSelected;
}

public class GD_DialogueManager : MonoBehaviour
{ private static GD_DialogueManager _instance;
    public static GD_DialogueManager Instance => _instance;

    [Header("Settings")]
    [SerializeField] private float defaultTypewriterSpeed = 0.05f;
    [SerializeField] private bool autoAdvanceAfterVoice = true;
    
    private IDialogueUI _ui;
    private DialogueData _currentDialogue;
    private DialogueNode _currentNode;
    private Coroutine _dialogueCoroutine;
    private bool _isPlaying;
    private bool _waitingForInput;

    public event System.Action<DialogueNode> OnNodeStart;
    public event System.Action<DialogueNode> OnNodeEnd;
    public event System.Action OnDialogueComplete;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }

    /// <summary>
    /// 注册 UI (支持多种 UI 实现)
    /// </summary>
    public void RegisterUI(IDialogueUI ui)
    {
        _ui = ui;
        _ui?.SetTypewriterSpeed(defaultTypewriterSpeed);
    }

    /// <summary>
    /// 开始对话
    /// </summary>
    public void StartDialogue(DialogueData dialogueData, string startNodeId = null)
    {
        if (_isPlaying)
        {
            StopDialogue();
        }

        _currentDialogue = dialogueData;
        _isPlaying = true;

        string firstNodeId = string.IsNullOrEmpty(startNodeId) 
            ? (dialogueData.nodes.Count > 0 ? dialogueData.nodes[0].id : null)
            : startNodeId;

        if (firstNodeId != null)
        {
            _dialogueCoroutine = StartCoroutine(PlayDialogueSequence(firstNodeId));
        }
    }

    /// <summary>
    /// 停止对话
    /// </summary>
    public void StopDialogue()
    {
        if (_dialogueCoroutine != null)
        {
            StopCoroutine(_dialogueCoroutine);
            _dialogueCoroutine = null;
        }

        _ui?.HideDialogue();
        _ui?.HideChoices();
        _isPlaying = false;
        _waitingForInput = false;
        _currentNode = null;
    }

    /// <summary>
    /// 继续对话 (用户点击)
    /// </summary>
    public void Continue()
    {
        if (!_isPlaying) return;

        if (_ui != null && _ui.IsTyping)
        {
            _ui.CompleteTyping();
        }
        else if (_waitingForInput)
        {
            _waitingForInput = false;
        }
    }

    private IEnumerator PlayDialogueSequence(string startNodeId)
    {
        string currentNodeId = startNodeId;

        while (!string.IsNullOrEmpty(currentNodeId) && _isPlaying)
        {
            _currentNode = _currentDialogue.GetNode(currentNodeId);
            
            if (_currentNode == null)
            {
                Debug.LogError($"Dialogue node not found: {currentNodeId}");
                break;
            }

            yield return PlayNode(_currentNode);

            // 处理选项分支
            if (_currentNode.choices != null && _currentNode.choices.Count > 0)
            {
                int selectedIndex = -1;
                _ui?.ShowChoices(_currentNode.choices, index => selectedIndex = index);

                yield return new WaitUntil(() => selectedIndex >= 0);

                _ui?.HideChoices();
                
                DialogueChoice selectedChoice = _currentNode.choices[selectedIndex];
                selectedChoice.onSelected?.Invoke();
                currentNodeId = selectedChoice.nextNodeId;
            }
            else
            {
                currentNodeId = _currentNode.nextNodeId;
            }
        }

        StopDialogue();
        OnDialogueComplete?.Invoke();
    }

    private IEnumerator PlayNode(DialogueNode node)
    {
        OnNodeStart?.Invoke(node);
        node.onNodeStart?.Invoke();

        // 显示对话
        _ui?.ShowDialogue(node.speakerName, node.text, node.speakerPortrait);

        // 播放语音
        AudioSource voiceSource = null;
        if (node.voiceClip != null)
        {
            voiceSource = AudioSystem.Instance.PlayVoice(node.id, node.voiceClip);
        }

        // 等待打字效果完成
        yield return new WaitWhile(() => _ui != null && _ui.IsTyping);

        // 等待条件
        if (node.displayDuration > 0)
        {
            // 固定时长
            yield return new WaitForSeconds(node.displayDuration);
        }
        else if (autoAdvanceAfterVoice && voiceSource != null)
        {
            // 等待语音结束
            yield return new WaitWhile(() => voiceSource.isPlaying);
        }
        else
        {
            // 等待玩家输入
            _waitingForInput = true;
            yield return new WaitUntil(() => !_waitingForInput);
        }

        node.onNodeEnd?.Invoke();
        OnNodeEnd?.Invoke(node);
    }

    /// <summary>
    /// 跳转到指定节点
    /// </summary>
    public void JumpToNode(string nodeId)
    {
        if (!_isPlaying) return;

        if (_dialogueCoroutine != null)
        {
            StopCoroutine(_dialogueCoroutine);
        }

        _dialogueCoroutine = StartCoroutine(PlayDialogueSequence(nodeId));
    }

    public bool IsPlaying => _isPlaying;
    public DialogueNode CurrentNode => _currentNode;
}
/// <summary>
/// 对话数据容器 ScriptableObject
/// </summary>
[CreateAssetMenu(fileName = "DialogueData", menuName = "Performance/Dialogue Data")]
public class DialogueData : ScriptableObject
{
    public List<DialogueNode> nodes = new List<DialogueNode>();
    
    public DialogueNode GetNode(string id)
    {
        return nodes.Find(n => n.id == id);
    }
}