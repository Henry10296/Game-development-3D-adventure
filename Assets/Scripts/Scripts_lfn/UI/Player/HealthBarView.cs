// HealthBarView.cs —— View，只管把值渲染到 UGUI
using UnityEngine;
using UnityEngine.UI;

public class HealthBarView : MonoBehaviour
{
    [Header("UGUI")]
    public Slider slider;      // Slider 方案：Fill Rect 指向 Fill
    public Image fillImage;    // 可空（不用渐变就留空）
    public UnityEngine.Gradient gradient;  // 可空

    [Header("效果")]
    public bool smooth = true;
    public float smoothSpeed = 10f;

    float _target;

    void Awake()
    {
        if (slider != null)
        {
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.wholeNumbers = false;
        }
    }

    void Update()
    {
        if (slider == null) return;
        if (smooth) slider.value = Mathf.Lerp(slider.value, _target, Time.deltaTime * smoothSpeed);
    }

    public void Render(float current, float max)
    {
        float ratio = max <= 0 ? 0f : current / max;
        _target = ratio;
        if (!smooth && slider != null) slider.value = _target;

        if (fillImage != null && gradient != null)
            fillImage.color = gradient.Evaluate(ratio);
    }

    // 可选：首帧强制到位
    public void RenderImmediate(float current, float max)
    {
        Render(current, max);
        if (slider != null) slider.value = _target;
    }
}