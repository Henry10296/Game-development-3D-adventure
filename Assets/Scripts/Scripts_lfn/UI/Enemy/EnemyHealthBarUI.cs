using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class EnemyHealthBarUI : MonoBehaviour
{
    [Header("绑定对象")]
    public EnemyHealth targetHealth;   // 敌人生命脚本
    public Slider slider;              // World Space Slider
    public Image fillImage;            // Slider Fill 的 Image（可空）
    public UnityEngine.Gradient colorGradient;     // 渐变（可空）
    public Image heartOverlay;         // 低血时显示的心形图层（可空）

    [Header("显示控制")]
    public bool smooth = true;
    public float smoothSpeed = 10f;
    [Range(0f, 1f)] public float lowHealthThreshold = 0.3f;

    private float _targetRatio = 1f;

    private void Awake()
    {
        // 兜底自动绑定
        if (slider == null) slider = GetComponentInChildren<Slider>(true);
        if (slider != null && fillImage == null && slider.fillRect != null)
            fillImage = slider.fillRect.GetComponent<Image>();
    }

    private void OnEnable()
    {
        if (targetHealth != null)
        {
            targetHealth.OnHealthChanged += HandleHealthChanged;
        }
        ImmediateRefresh();
        StartCoroutine(RefreshAtEndOfFrame()); // 抗时序兜底
    }

    private void OnDisable()
    {
        if (targetHealth != null)
            targetHealth.OnHealthChanged -= HandleHealthChanged;
    }

    private IEnumerator RefreshAtEndOfFrame()
    {
        yield return new WaitForEndOfFrame();
        ImmediateRefresh();
    }

    private void ImmediateRefresh()
    {
        if (slider == null) return;

        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;

        float cur = targetHealth ? targetHealth.CurrentHealth : 0f;
        float max = targetHealth ? targetHealth.MaxHealth : 1f;
        _targetRatio = max <= 0 ? 0 : cur / max;

        // 启动直接写入到位
        slider.value = _targetRatio;
        UpdateColorAndHeart(_targetRatio);
    }

    private void Update()
    {
        if (!smooth || slider == null) return;

        slider.value = Mathf.Lerp(slider.value, _targetRatio, Time.deltaTime * smoothSpeed);
        UpdateColorAndHeart(slider.value);
    }

    private void HandleHealthChanged(float current, float max, float delta)
    {
        _targetRatio = max <= 0 ? 0 : current / max;

        if (!smooth && slider != null)
        {
            slider.value = _targetRatio;
            UpdateColorAndHeart(_targetRatio);
        }
        else
        {
            // 平滑模式下由 Update 逐帧推进，这里只更新心形开关（避免一帧延迟）
            if (heartOverlay) heartOverlay.enabled = _targetRatio <= lowHealthThreshold;
        }
    }

    private void UpdateColorAndHeart(float ratio)
    {
        if (fillImage && colorGradient != null)
            fillImage.color = colorGradient.Evaluate(ratio);

        if (heartOverlay)
            heartOverlay.enabled = ratio <= lowHealthThreshold;
    }
}
