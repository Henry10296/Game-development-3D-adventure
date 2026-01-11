using System.Collections;
using TMPro;
using UnityEngine;

public class AreaTipUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TMP_Text messageText;

    [Header("Fade Switches (Debug / Design)")]
    [SerializeField] private bool useFadeIn = true;
    [SerializeField] private bool useFadeOut = true;

    [Header("Timing")]
    [SerializeField] private float fadeInDuration = 0.35f;
    [SerializeField] private float stayDuration = 2.0f;
    [SerializeField] private float fadeOutDuration = 0.35f;

    private Coroutine currentRoutine;

    private void Awake()
    {
        if (!canvasGroup) canvasGroup = GetComponent<CanvasGroup>();

        // ✅ 永远Active，但默认不可见
        canvasGroup.alpha = 0f;

        // ✅ 不挡交互（提示类UI一般不需要挡鼠标）
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    public void Show(string message)
    {
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        currentRoutine = StartCoroutine(ShowRoutine(message));
    }

    private IEnumerator ShowRoutine(string message)
    {
        messageText.text = message;

        // ===== Fade In / Instant In =====
        if (useFadeIn) yield return Fade(0f, 1f, fadeInDuration);
        else canvasGroup.alpha = 1f;

        // ===== Stay =====
        yield return new WaitForSeconds(stayDuration);

        // ===== Fade Out / Instant Out =====
        if (useFadeOut) yield return Fade(1f, 0f, fadeOutDuration);
        else canvasGroup.alpha = 0f;

        // ✅ 不要 SetActive(false)！保持一直可调用
        currentRoutine = null;
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        if (duration <= 0f)
        {
            canvasGroup.alpha = to;
            yield break;
        }

        float t = 0f;
        canvasGroup.alpha = from;

        while (t < duration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }

        canvasGroup.alpha = to;
    }
    public void ShowTest()
    {
        Show("进入 测试区域");
    }

}
