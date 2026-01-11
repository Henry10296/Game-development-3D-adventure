using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class TeachingUIManager : MonoBehaviour
{
    public static TeachingUIManager Instance;

    [Header("UI References")]
    public GameObject backgroundPanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI contentText;
    public VideoPlayer videoPlayer;

    private void Awake()
    {
        Instance = this;
        backgroundPanel.SetActive(false);
    }

    public void ShowTeaching(TeachingData data)
    {
        backgroundPanel.SetActive(true);

        titleText.text = data.title;
        contentText.text = data.content;

        videoPlayer.clip = data.video;
        videoPlayer.Play();

        Time.timeScale = 0f; // 可选：暂停游戏
    }

    public void CloseTeaching()
    {
        videoPlayer.Stop();
        backgroundPanel.SetActive(false);

        Time.timeScale = 1f;
    }
}