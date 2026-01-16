using DialogueSystem;
using UnityEngine;
using UnityEngine.UI;

public class DialogueEndingUI : MonoBehaviour
{
    [Header("References")]
    public NodeTreeRunner nodeTreeRunner;

    [Header("Endings")]
    public DialogueTree ending1;
    public DialogueTree ending2;
    public DialogueTree ending3;
    public DialogueTree ending4;

    [Header("UI")]
    public GameObject panelRoot;
    public Button ending1Button;
    public Button ending2Button;
    public Button ending3Button;
    public Button ending4Button;

    private void Awake()
    {
        if (nodeTreeRunner == null)
            nodeTreeRunner = FindObjectOfType<NodeTreeRunner>();
    }

    private void Start()
    {
        BindButton(ending1Button, ending1);
        BindButton(ending2Button, ending2);
        BindButton(ending3Button, ending3);
        BindButton(ending4Button, ending4);

        if (panelRoot != null)
            ApplyCursorState(panelRoot.activeSelf);
    }

    private void BindButton(Button button, DialogueTree tree)
    {
        if (button == null)
            return;

        button.onClick.RemoveAllListeners();
        button.interactable = tree != null;
        button.onClick.AddListener(() => OnEndingSelected(tree));
    }

    public void SetPanelActive(bool active)
    {
        if (panelRoot != null)
            panelRoot.SetActive(active);

        ApplyCursorState(active);
    }

    private void OnEndingSelected(DialogueTree tree)
    {
        if (tree == null || nodeTreeRunner == null)
            return;

        nodeTreeRunner.SetNodeTree(tree);
        nodeTreeRunner.SetCanDialogue(true);
        tree.OnTreeStart();

        SetPanelActive(false);
    }

    private void ApplyCursorState(bool uiActive)
    {
        if (uiActive)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
