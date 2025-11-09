using UnityEngine;

public class HandColliderScript : MonoBehaviour
{
    // 伤害值
    public float damageAmount = 10f;

    private bool canDealDamage = false;  // 是否可以造成伤害

    // 允许战斗状态时启用伤害检测
    public void EnableDamageDetection(bool enable)
    {
        canDealDamage = enable;
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (canDealDamage && other.CompareTag("Player"))
        {
            Health playerHealth = other.GetComponent<Health>();
            if (playerHealth != null)
            {
                
                // 扣除血量
                playerHealth.TakeDamage(damageAmount);
            }
        }
    }
}