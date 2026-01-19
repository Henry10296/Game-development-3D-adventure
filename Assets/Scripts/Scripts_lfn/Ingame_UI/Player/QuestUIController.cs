using UnityEngine;
using UnityEngine.UI;
using TMPro;   // 如果你用 TextMeshPro

public class QuestUIController : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;

    // 可选：显示进度，比如 "1/3"
    public TextMeshProUGUI progressText;

    [Header("Fade")]
    public bool fadeOnCompleted = true;
    public float fadeDelay = 3f;
    public float fadeDuration = 0.5f;

    private Coroutine fadeRoutine;

    // 设置当前任务标题+描述
    public void SetQuest(string title, string description)
    {
        if (titleText != null)
            titleText.text = title;

        if (descriptionText != null)
            descriptionText.text = description;

        ResetFade();
    }

    // 更新任务进度，比如 "2/5" 或 "已完成"
    public void SetProgress(string progress)
    {
        if (progressText != null)
            progressText.text = progress;

        if (!string.IsNullOrEmpty(progress) && progress == "Completed")
        {
            if (fadeOnCompleted)
                StartFadeOut();
            return;
        }

        ResetFade();
    }

    public void StartFadeOut()
    {
        if (!fadeOnCompleted)
            return;

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(FadeOutRoutine());
    }

    private void ResetFade()
    {
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
            fadeRoutine = null;
        }

        SetAlpha(1f);
    }

    private System.Collections.IEnumerator FadeOutRoutine()
    {
        SetAlpha(1f);
        yield return new WaitForSeconds(fadeDelay);

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Clamp01(1f - (t / fadeDuration));
            SetAlpha(alpha);
            yield return null;
        }

        SetAlpha(0f);
        fadeRoutine = null;
    }

    private void SetAlpha(float alpha)
    {
        if (titleText != null)
        {
            var c = titleText.color;
            c.a = alpha;
            titleText.color = c;
        }

        if (descriptionText != null)
        {
            var c = descriptionText.color;
            c.a = alpha;
            descriptionText.color = c;
        }

        if (progressText != null)
        {
            var c = progressText.color;
            c.a = alpha;
            progressText.color = c;
        }
    }
}
