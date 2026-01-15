using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TeachingUIManager : MonoBehaviour
{
    public static TeachingUIManager Instance;

    public GameObject backgroundPanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI contentText;

    private void Awake()
    {
        Instance = this;
        backgroundPanel.SetActive(false);
    }

    public void ShowTeaching(TutorialData data)
    {
        backgroundPanel.SetActive(true);

        titleText.text = data.title;
        contentText.text = data.content;

        TeachingVideoController.Instance.Play(data.videoClip);

        Time.timeScale = 0f;
    }


    public void CloseTeaching()
    {
        TeachingVideoController.Instance.Stop();
        backgroundPanel.SetActive(false);

        Time.timeScale = 1f;
    }
}