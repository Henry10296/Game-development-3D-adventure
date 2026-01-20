using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndGameFlow : MonoBehaviour
{
    private static EndGameFlow _instance;

    [SerializeField] private string endSceneName = "EndScene";
    [SerializeField] private float fadeDuration = 1.8f;
    [SerializeField] private Color fadeColor = Color.white;

    private Image _fadeImage;

    public static bool Begin(string endSceneName, float fadeDuration, Color fadeColor)
    {
        if (_instance != null)
        {
            return false;
        }

        var go = new GameObject("EndGameFlow");
        DontDestroyOnLoad(go);
        var flow = go.AddComponent<EndGameFlow>();
        flow.endSceneName = string.IsNullOrWhiteSpace(endSceneName) ? "EndScene" : endSceneName;
        flow.fadeDuration = Mathf.Max(0.1f, fadeDuration);
        flow.fadeColor = fadeColor;
        _instance = flow;
        flow.StartCoroutine(flow.Run());
        return true;
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    private IEnumerator Run()
    {
        BuildFadeCanvas();
        yield return Fade(0f, 1f, fadeDuration);
        SceneManager.LoadScene(endSceneName);
        yield return null;
        Destroy(gameObject);
    }

    private void BuildFadeCanvas()
    {
        var canvasGo = new GameObject("EndFadeCanvas");
        canvasGo.transform.SetParent(transform, false);

        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasGo.AddComponent<GraphicRaycaster>();

        var imageGo = new GameObject("FadeImage");
        imageGo.transform.SetParent(canvasGo.transform, false);
        var image = imageGo.AddComponent<Image>();
        var rect = imageGo.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        _fadeImage = image;
        SetFadeAlpha(0f);
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        if (_fadeImage == null)
        {
            yield break;
        }

        float t = 0f;
        SetFadeAlpha(from);
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float ratio = duration <= 0f ? 1f : Mathf.Clamp01(t / duration);
            float a = Mathf.Lerp(from, to, ratio);
            SetFadeAlpha(a);
            yield return null;
        }

        SetFadeAlpha(to);
    }

    private void SetFadeAlpha(float alpha)
    {
        if (_fadeImage == null)
        {
            return;
        }

        var color = fadeColor;
        color.a = alpha;
        _fadeImage.color = color;
    }
}
