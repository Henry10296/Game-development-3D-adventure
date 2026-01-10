using UnityEngine;

public class AreaTrigger : MonoBehaviour
{
    [SerializeField] private string areaName = "森林区域";
    [SerializeField] private AreaTipUI areaTipUI;
    [SerializeField] private bool triggerOnlyOnce = true;

    private bool hasTriggered = false;

    private void Reset()
    {
        // 自动勾选Trigger（有时方便）
        Collider col = GetComponent<Collider>();
        if (col) col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggerOnlyOnce && hasTriggered) return;

        if (other.CompareTag("Player"))
        {
            hasTriggered = true;
            if (areaTipUI != null)
            {
                areaTipUI.Show($"进入 {areaName}");
            }
            else
            {
                Debug.LogWarning("AreaTipUI 未绑定！");
            }
        }
    }
    // ✅ 给按钮用：点一下就弹一次提示
    public void TriggerAreaTipFromButton()
    {
        if (areaTipUI == null)
        {
            Debug.LogWarning("AreaTipUI 未绑定！");
            return;
        }

        areaTipUI.Show($"进入 {areaName}");
    }

    // 你原来的 OnTriggerEnter 也可以保留/不保留
}