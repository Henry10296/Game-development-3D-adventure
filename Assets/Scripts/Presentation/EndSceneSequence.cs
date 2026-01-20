using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndSceneSequence : MonoBehaviour
{
    [Header("Text")]
    [SerializeField] private string[] lineTexts = { "The End" };
    [SerializeField] private TMP_Text[] lineLabels;

    [Header("Timing")]
    [SerializeField] private float lineFadeDuration = 1f;
    [SerializeField] private float lineIntervalMin = 1f;
    [SerializeField] private float lineIntervalMax = 2f;
    [SerializeField] private float returnDelay = 2f;

    [Header("Layout")]
    [SerializeField] private bool placeAtBottom = true;
    [SerializeField] private float fontSize = 64f;
    [SerializeField] private float lineSpacing = 80f;
    [SerializeField] private Color textColor = Color.white;

    [Header("Scene")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private bool returnToMainMenu = true;

    private void Awake()
    {
        if (lineIntervalMax < lineIntervalMin)
        {
            lineIntervalMax = lineIntervalMin;
        }
    }

    private void Start()
    {
        EnsureLines();
        StartCoroutine(PlaySequence());
    }

    private void EnsureLines()
    {
        if (lineLabels != null && lineLabels.Length > 0)
        {
            InitializeLineAlpha(lineLabels);
            return;
        }

        if (lineTexts == null || lineTexts.Length == 0)
        {
            lineTexts = new[] { "The End" };
        }

        int count = Mathf.Clamp(lineTexts.Length, 1, 3);

        var canvasGo = new GameObject("EndCanvas");
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 0;

        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasGo.AddComponent<GraphicRaycaster>();

        var bgGo = new GameObject("Background");
        bgGo.transform.SetParent(canvasGo.transform, false);
        var bgImage = bgGo.AddComponent<Image>();
        bgImage.color = Color.black;
        var bgRect = bgGo.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        lineLabels = new TMP_Text[count];

        float baseY = placeAtBottom ? 140f : 0f;
        float startY = baseY + (count - 1) * lineSpacing * 0.5f;

        for (int i = 0; i < count; i++)
        {
            var textGo = new GameObject($"Line{i + 1}");
            textGo.transform.SetParent(canvasGo.transform, false);
            var tmp = textGo.AddComponent<TextMeshProUGUI>();
            tmp.text = lineTexts[i];
            tmp.fontSize = fontSize;
            tmp.color = textColor;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.enableWordWrapping = false;

            var rect = textGo.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, placeAtBottom ? 0f : 0.5f);
            rect.anchorMax = rect.anchorMin;
            rect.anchoredPosition = new Vector2(0f, startY - i * lineSpacing);
            rect.sizeDelta = new Vector2(1600f, fontSize * 1.5f);

            lineLabels[i] = tmp;
        }

        InitializeLineAlpha(lineLabels);
    }

    private void InitializeLineAlpha(TMP_Text[] lines)
    {
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i] == null)
            {
                continue;
            }

            var color = lines[i].color;
            color.a = 0f;
            lines[i].color = color;
        }
    }

    private IEnumerator PlaySequence()
    {
        if (lineLabels == null || lineLabels.Length == 0)
        {
            yield break;
        }

        int count = Mathf.Min(lineLabels.Length, 3);

        for (int i = 0; i < count; i++)
        {
            var line = lineLabels[i];
            if (line != null)
            {
                yield return FadeLine(line, 0f, 1f, lineFadeDuration);
            }

            if (i < count - 1)
            {
                float wait = Random.Range(lineIntervalMin, lineIntervalMax);
                if (wait > 0f)
                {
                    yield return new WaitForSecondsRealtime(wait);
                }
            }
        }

        if (returnToMainMenu)
        {
            if (returnDelay > 0f)
            {
                yield return new WaitForSecondsRealtime(returnDelay);
            }

            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    private IEnumerator FadeLine(TMP_Text line, float from, float to, float duration)
    {
        float t = 0f;
        SetLineAlpha(line, from);
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float ratio = duration <= 0f ? 1f : Mathf.Clamp01(t / duration);
            float a = Mathf.Lerp(from, to, ratio);
            SetLineAlpha(line, a);
            yield return null;
        }

        SetLineAlpha(line, to);
    }

    private static void SetLineAlpha(TMP_Text line, float alpha)
    {
        var color = line.color;
        color.a = alpha;
        line.color = color;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoSpawnInEndScene()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.name != "End")
        {
            return;
        }

        if (FindObjectOfType<EndSceneSequence>() != null)
        {
            return;
        }

        var go = new GameObject("EndSceneSequence");
        go.AddComponent<EndSceneSequence>();
    }
}
