using UnityEngine;

namespace Test_script
{
    public class HandColliderScript : MonoBehaviour
    {
        // 伤害值
        public float damageAmount = 10f;

        private bool canDealDamage = false;  // 是否可以造成伤害
        [SerializeField] private float hitCooldown = 0.2f;
        private float lastHitTime = -999f;
        private EnemyAttackDetectionConfig attackConfig;

        // 允许战斗状态时启用伤害检测
        public void EnableDamageDetection(bool enable)
        {
            canDealDamage = enable;
            Debug.Log($"[HandColliderScript] EnableDamageDetection={enable} on {name}");
        }

        private void OnTriggerEnter(Collider other)
        {
            Debug.Log($"[HandColliderScript] Trigger enter: {other.name} tag={other.tag} layer={LayerMask.LayerToName(other.gameObject.layer)}");
            TryDealDamage(other);
        }

        private void OnTriggerStay(Collider other)
        {
            TryDealDamage(other);
        }

        private void TryDealDamage(Collider other)
        {

            if (!canDealDamage)
                return;

            if (Time.time - lastHitTime < hitCooldown)
                return;
            if (other.transform.root == transform.root)
                return;
            if (other.CompareTag("PerfectDodgeCollider"))
                return;
            bool isPlayer = other.CompareTag("Player") || other.transform.root.CompareTag("Player");
            if (isPlayer)
            {
                var playerCombat = other.GetComponentInParent<PlayerCombatController>();
                if (playerCombat != null)
                {
                    if (attackConfig == null)
                        attackConfig = new EnemyAttackDetectionConfig();
                    attackConfig.damage = Mathf.RoundToInt(damageAmount);
                    attackConfig.detectionTime = hitCooldown;
                    playerCombat.PlayerOnHit(attackConfig, transform);
                    Debug.Log($"[HandColliderScript] Deal damage via PlayerOnHit {attackConfig.damage}");
                }
                else if (PlayerManager.Instance != null)
                {
                    PlayerManager.Instance.Damage(damageAmount);
                    Debug.Log($"[HandColliderScript] Deal damage {damageAmount} to PlayerManager");
                }
                lastHitTime = Time.time;
            }
        }
    
    }
}
