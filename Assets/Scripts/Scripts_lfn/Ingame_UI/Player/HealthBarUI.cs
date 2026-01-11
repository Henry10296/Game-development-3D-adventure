// HealthBarUI.cs (robust init)

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Scripts_lfn.UI.Player
{
    public class HealthBarUI : MonoBehaviour
    {
        [Header("Bindings")]
        //public Health targetHealth;    // 指向玩家的 Health
        public Slider slider;          // Slider 方案：Fill Rect 指向 Fill（你的层级已正确）
        public Image fillImage;        // 不用渐变可留空
        public UnityEngine.Gradient colorGradient; // 不用渐变可留空

        [Header("Pneuma")]
        public Slider pneumaSlider;
        public Image pneumaFillImage;
        public UnityEngine.Gradient pneumaGradient;
        public bool pneumaSmooth = true;
        public float pneumaSmoothSpeed = 1f;

        [Header("Display")]
        public bool smooth = true;
        public float smoothSpeed = 1f;

        private float _targetRatio = 1f;
        private float _targetPneumaRatio = 1f;
        private bool _bound;

        private void OnEnable()
        {
            TryBindPlayer();
            StartCoroutine(RefreshAtEndOfFrame());
        }

        private void OnDisable()
        {
            // 同样要检查，防止游戏退出时单例已经被销毁了导致报错
            if (_bound && PlayerManager.Instance != null)
            {
                PlayerManager.Instance.OnHealthChanged -= HandleHealthChanged;
                _bound = false;
            }
        }
        private IEnumerator RefreshAtEndOfFrame()
        {
            yield return new WaitForEndOfFrame();
            ImmediateRefresh();
        }

        private void ImmediateRefresh()
        {
            if (PlayerManager.Instance == null) return;
            if (slider != null)
            {
                // 确保范围
                slider.minValue = 0f;
                slider.maxValue = 1f;
                slider.wholeNumbers = false;

                // 从 targetHealth 读真实比例（若 targetHealth 还没Awake，这里可能是0，但下一帧兜底会再写一次）
                float cur = PlayerManager.Instance._runtimeStat.currentHealth;
                float max = PlayerManager.Instance._runtimeStat.maxHealth;
                _targetRatio = max <= 0 ? 0f : cur / max;

                // 启动就直接写入到位（不等 Lerp），保证视觉满格
                slider.value = _targetRatio;
                UpdateColor(_targetRatio);
            }

            if (pneumaSlider == null) return;
            pneumaSlider.minValue = 0f;
            pneumaSlider.maxValue = 1f;
            pneumaSlider.wholeNumbers = false;

            float curPneuma = PlayerManager.Instance._runtimeStat.pneuma;
            float maxPneuma = PlayerManager.Instance._runtimeStat.maxPneuma;
            _targetPneumaRatio = maxPneuma <= 0 ? 0f : Mathf.Clamp01(curPneuma / maxPneuma);

            pneumaSlider.value = _targetPneumaRatio;
            UpdatePneumaColor(_targetPneumaRatio);
        }

        private void Update()
        {
            TryBindPlayer();
            UpdateTargetsFromPlayer();

            // 只处理平滑逻辑
            if (smooth && slider != null)
            {
                // 如果当前显示的值 和 目标值 差距很小，就不算了，节省性能
                if (Mathf.Abs(slider.value - _targetRatio) > 0.001f)
                {
                    slider.value = Mathf.Lerp(slider.value, _targetRatio, Time.deltaTime * smoothSpeed);
                    UpdateColor(slider.value);
                }
            }

            // Pneuma 的平滑逻辑同理
            if (pneumaSmooth && pneumaSlider != null)
            {
                if (Mathf.Abs(pneumaSlider.value - _targetPneumaRatio) > 0.001f)
                {
                    pneumaSlider.value = Mathf.Lerp(pneumaSlider.value, _targetPneumaRatio, Time.deltaTime * pneumaSmoothSpeed);
                    UpdatePneumaColor(pneumaSlider.value);
                }
            }
        }

        private void HandleHealthChanged(float current, float max, float delta)
        {
            _targetRatio = max <= 0 ? 0f : current / max;

            if (slider != null && !smooth)
            {
                slider.value = _targetRatio;      // 非平滑模式直接更新
                UpdateColor(_targetRatio);
            }
        }

        private void UpdateColor(float ratio)
        {
            // 不用渐变就让 colorGradient 为空，或直接注释掉本方法的调用
            if (fillImage != null && colorGradient != null)
                fillImage.color = colorGradient.Evaluate(ratio);
        }

        private void UpdatePneumaColor(float ratio)
        {
            if (pneumaFillImage != null && pneumaGradient != null)
                pneumaFillImage.color = pneumaGradient.Evaluate(ratio);
        }

        private void TryBindPlayer()
        {
            if (_bound) return;
            if (PlayerManager.Instance == null) return;

            PlayerManager.Instance.OnHealthChanged += HandleHealthChanged;
            _bound = true;
            ImmediateRefresh();
        }

        private void UpdateTargetsFromPlayer()
        {
            if (PlayerManager.Instance == null) return;

            float cur = PlayerManager.Instance._runtimeStat.currentHealth;
            float max = PlayerManager.Instance._runtimeStat.maxHealth;
            _targetRatio = max <= 0 ? 0f : Mathf.Clamp01(cur / max);

            float curPneuma = PlayerManager.Instance._runtimeStat.pneuma;
            float maxPneuma = PlayerManager.Instance._runtimeStat.maxPneuma;
            _targetPneumaRatio = maxPneuma <= 0 ? 0f : Mathf.Clamp01(curPneuma / maxPneuma);

            if (!smooth && slider != null)
            {
                slider.value = _targetRatio;
                UpdateColor(_targetRatio);
            }

            if (!pneumaSmooth && pneumaSlider != null)
            {
                pneumaSlider.value = _targetPneumaRatio;
                UpdatePneumaColor(_targetPneumaRatio);
            }
        }
    }
}
