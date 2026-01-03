using UnityEngine;

[RequireComponent(typeof(Collider))]
public class SwordColliderScript : MonoBehaviour
{
    // 伤害值
    public float damageAmount = 10f;

    private bool canDealDamage = true;  // 是否可以造成伤害

    // 允许战斗状态时启用伤害检测
    public void EnableDamageDetection(bool enable)
    {
        canDealDamage = enable;
        Debug.Log("Enable Damage Detection");
    }

    private void OnTriggerEnter(Collider other)
    {
        canDealDamage = true;
        Debug.Log("监测到碰撞体: " + other.name);
        if (canDealDamage && other.CompareTag("Enemy"))
        {
            Debug.Log("进入if");
            EnemyHealth Health = other.GetComponent<EnemyHealth>();
            if (Health != null)
            {
                // 扣除血量
                Health.TakeDamage(damageAmount);
            }
        }
    }
}