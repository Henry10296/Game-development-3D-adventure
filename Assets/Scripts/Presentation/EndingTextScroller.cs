using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndingTextScroller : MonoBehaviour
{
    [Header("Text")]
    [SerializeField] private TextMeshProUGUI textLabel;
    [TextArea(3, 10)]
    [SerializeField] private string content;

    [Header("Scroll")]
    [SerializeField] private Vector2 startAnchoredPos = new Vector2(0f, -400f);
    [SerializeField] private Vector2 endAnchoredPos = new Vector2(0f, 400f);
    [SerializeField] private float scrollDuration = 10f;
    [SerializeField] private bool useUnscaledTime = true;

    [Header("Scene")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private float returnDelay = 1f;

    private RectTransform _rect;
    private Coroutine _routine;

    private void Awake()
    {
        if (textLabel == null)
        {
            textLabel = GetComponentInChildren<TextMeshProUGUI>();
        }

        if (textLabel == null)
        {
            Debug.LogWarning("[EndingTextScroller] Text component not assigned.", this);
            return;
        }

        _rect = textLabel.rectTransform;

        if (!string.IsNullOrEmpty(content))
        {
            textLabel.text = content;
        }

        _rect.anchoredPosition = startAnchoredPos;
    }

    private void OnEnable()
    {
        if (textLabel == null || _rect == null)
        {
            return;
        }

        if (_routine != null)
        {
            StopCoroutine(_routine);
        }

        _routine = StartCoroutine(ScrollRoutine());
    }

    private IEnumerator ScrollRoutine()
    {
        float t = 0f;
        while (t < scrollDuration)
        {
            t += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            float ratio = scrollDuration <= 0f ? 1f : Mathf.Clamp01(t / scrollDuration);
            _rect.anchoredPosition = Vector2.Lerp(startAnchoredPos, endAnchoredPos, ratio);
            yield return null;
        }

        _rect.anchoredPosition = endAnchoredPos;

        if (returnDelay > 0f)
        {
            if (useUnscaledTime)
            {
                yield return new WaitForSecondsRealtime(returnDelay);
            }
            else
            {
                yield return new WaitForSeconds(returnDelay);
            }
        }

        if (!string.IsNullOrWhiteSpace(mainMenuSceneName))
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    public void RestartScroll()
    {
        if (!isActiveAndEnabled || textLabel == null || _rect == null)
        {
            return;
        }

        if (_routine != null)
        {
            StopCoroutine(_routine);
        }

        _rect.anchoredPosition = startAnchoredPos;
        _routine = StartCoroutine(ScrollRoutine());
    }
}
