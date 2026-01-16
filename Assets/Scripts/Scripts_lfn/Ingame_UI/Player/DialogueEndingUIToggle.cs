using UnityEngine;

public class DialogueEndingUIToggle : MonoBehaviour
{
    [Header("References")]
    public DialogueEndingUI endingUI;
    public GameObject panelRoot;

    [Header("Behavior")]
    public bool showOnStart = false;
    public KeyCode toggleKey = KeyCode.None;

    private void Start()
    {
        SetUIActive(showOnStart);
    }

    private void Update()
    {
        if (toggleKey == KeyCode.None)
            return;

        if (Input.GetKeyDown(toggleKey))
            SetUIActive(!IsPanelActive());
    }

    public void ShowUI()
    {
        SetUIActive(true);
    }

    public void HideUI()
    {
        SetUIActive(false);
    }

    public void SetUIActive(bool active)
    {
        if (endingUI != null)
        {
            endingUI.SetPanelActive(active);
            return;
        }

        if (panelRoot != null)
            panelRoot.SetActive(active);

        if (active)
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

    private bool IsPanelActive()
    {
        if (endingUI != null && endingUI.panelRoot != null)
            return endingUI.panelRoot.activeSelf;

        return panelRoot != null && panelRoot.activeSelf;
    }
}
