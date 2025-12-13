using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemCollectEntryUI : MonoBehaviour
{
    [Header("UI References")]
    public Image iconImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI countText;

    [Header("Data")]
    public string itemId;   // 这条记录对应的物品ID

    [HideInInspector] public ItemCollectUIController owner;

    // 生命周期 & 渐隐
    [HideInInspector] public float lifeTime = 5f;      // 显示多久开始消失
    [HideInInspector] public float fadeDuration = 0.5f; // 渐隐时间

    private float _timer = 0f;
    private bool _fading = false;
    private CanvasGroup _canvasGroup;

    private void Awake()
    {
        // 确保有 CanvasGroup 用来调透明度
        _canvasGroup = GetComponent<CanvasGroup>();
        if (_canvasGroup == null)
            _canvasGroup = gameObject.AddComponent<CanvasGroup>();

        _canvasGroup.alpha = 1f;
    }

    private void Update()
    {
        if (owner == null) return; // 被控制器销毁时不用继续计时

        if (!_fading)
        {
            _timer += Time.unscaledDeltaTime; // UI 一般用 unscaled 更不受暂停影响
            if (_timer >= lifeTime)
            {
                _fading = true;
                _timer = 0f;
            }
        }
        else
        {
            _timer += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(_timer / fadeDuration);
            _canvasGroup.alpha = 1f - t;

            if (t >= 1f)
            {
                // 告诉控制器：我到时间了，可以删我了
                owner.NotifyEntryExpired(this);
            }
        }
    }

    /// <summary>
    /// 初始化这条条目
    /// </summary>
    public void Setup(string id, Sprite icon, string displayName, int count,
                      ItemCollectUIController ownerRef, float life, float fade)
    {
        itemId = id;
        owner = ownerRef;
        lifeTime = life;
        fadeDuration = fade;

        _timer = 0f;
        _fading = false;
        if (_canvasGroup != null) _canvasGroup.alpha = 1f;

        if (iconImage != null && icon != null)
            iconImage.sprite = icon;

        if (nameText != null)
            nameText.text = displayName;

        if (countText != null)
            countText.text = "x" + count;
    }

    /// <summary>
    /// 当同类物品再次收集时：更新数量
    /// </summary>
    public void AddAmount(int delta, int newTotal)
    {
        if (countText != null)
            countText.text = "x" + newTotal;
    }

    /// <summary>
    /// 同类物品再次收集时，刷新生命时间（避免立刻消失）
    /// </summary>
    public void RefreshLifetime()
    {
        _timer = 0f;
        _fading = false;
        if (_canvasGroup != null) _canvasGroup.alpha = 1f;
    }
}
