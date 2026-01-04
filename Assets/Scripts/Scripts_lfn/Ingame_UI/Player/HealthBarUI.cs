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

        [Header("Display")]
        public bool smooth = true;
        public float smoothSpeed = 10f;

        private float _targetRatio = 1f;

        private void OnEnable()
        {
            //if (targetHealth != null)
            PlayerManager.Instance.OnHealthChanged += HandleHealthChanged;

            // —— 初始化：第一时间按当前生命值刷新一次 UI
            ImmediateRefresh();

            // —— 抗时序兜底：等到一帧结束，再强制刷新一次
            StartCoroutine(RefreshAtEndOfFrame());
        }

        private void OnDisable()
        {
            //if (targetHealth != null)
            PlayerManager.Instance.OnHealthChanged -= HandleHealthChanged;
        }

        private IEnumerator RefreshAtEndOfFrame()
        {
            yield return new WaitForEndOfFrame();
            ImmediateRefresh();
        }

        private void ImmediateRefresh()
        {
            if (slider == null) return;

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

        private void Update()
        {
            if (!smooth || slider == null) return;

            slider.value = Mathf.Lerp(slider.value, _targetRatio, Time.deltaTime * smoothSpeed);
            UpdateColor(slider.value);
            ImmediateRefresh();

            // —— 抗时序兜底：等到一帧结束，再强制刷新一次
            StartCoroutine(RefreshAtEndOfFrame());
            
            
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
    }
}
