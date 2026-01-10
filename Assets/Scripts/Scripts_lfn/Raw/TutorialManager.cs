/*using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Video;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance;

    [Header("UI 界面绑定")]
    public GameObject tutorialPanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI contentText;
    public RawImage displayRawImage; // 绑定 UI 里的那个展示框

    private VideoPlayer activePlayer;

    void Awake()
    {
        Instance = this;
        tutorialPanel.SetActive(false);
    }

    public void ShowTutorial(TutorialData data, VideoPlayer incomingPlayer)
    {
        titleText.text = data.title;
        contentText.text = data.content;

        if (incomingPlayer != null)
        {
            activePlayer = incomingPlayer;
            // 关键：把 UI 相框的贴图指向当前播放器对应的 Render Texture
            displayRawImage.texture = activePlayer.targetTexture; 
            activePlayer.Play();
        }

        tutorialPanel.SetActive(true);
        Time.timeScale = 0f; // 魂类暂停
        Cursor.lockState = CursorLockMode.None;
    }

    public void CloseTutorial()
    {
        if (activePlayer != null) activePlayer.Stop();
        tutorialPanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
    }
}*/