using UnityEngine;

public class SwordColliderScript : MonoBehaviour
{
    // 伤害值
    public float damageAmount = 10f;

    // 当与敌人发生碰撞时扣除敌人血量
    private void OnTriggerEnter(Collider other)
    {
        // 确保只有在玩家攻击状态下才扣血
        if (Play.instance.IsAttacking() && other.CompareTag("Enemy"))
        {
            // 获取敌人 Health 组件
            Health enemyHealth = other.GetComponent<Health>();
            if (enemyHealth != null)
            {
                // 扣除敌人血量
                enemyHealth.TakeDamage(damageAmount);
            }
        }
    }
}