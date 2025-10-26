using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DamageZone : MonoBehaviour
{
    [Header("Damage Settings")]
    public float damageAmount = 10f;       // 每次伤害数值
    public float damageCooldown = 1f;      // 每次受伤之间的间隔（秒）

    [Header("Target")]
    public string targetTag = "Player";    // 检测的标签（通常是 Player）

    private float _lastDamageTime;

    private void Reset()
    {
        // 自动把 Collider 改为触发器
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        TryDamage(other);
    }

    private void OnTriggerStay(Collider other)
    {
        // 玩家停留时持续受伤（间隔触发）
        TryDamage(other);
    }

    private void TryDamage(Collider other)
    {
        if (!other.CompareTag(targetTag)) return;

        // 防止伤害过快
        if (Time.time - _lastDamageTime < damageCooldown) return;

        // 查找玩家身上的 Health 组件
        Health health = other.GetComponent<Health>();
        if (health != null)
        {
            health.TakeDamage(damageAmount);
            Debug.Log($"{other.name} 受到伤害：-{damageAmount}，当前血量 {health.CurrentHealth}");
        }

        _lastDamageTime = Time.time;
        Debug.Log("玩家受伤");
    }
}