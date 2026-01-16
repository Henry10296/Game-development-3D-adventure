using UnityEngine;

// Weaponless attack detection for Stone boss.
public class StoneBossAttackDetection : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private Transform detectionCenter;
    [SerializeField] private float detectionRadius = 20f;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private bool hitOncePerWindow = true;

    private EnemyAttackDetectionConfig currentConfig;
    private bool isAttacking;
    private bool hasHit;
    private float attackEndTime;
    private readonly Collider[] hits = new Collider[4];

    private void Update()
    {
        if (!isAttacking)
            return;

        if (Time.time >= attackEndTime)
        {
            EndAttacking();
            return;
        }

        CheckHit();
    }

    public void StartAttacking(EnemyAttackDetectionConfig config)
    {
        if (config == null)
            return;

        currentConfig = config;
        isAttacking = true;
        hasHit = false;
        attackEndTime = Time.time + config.detectionTime;
    }

    public void EndAttacking()
    {
        isAttacking = false;
        currentConfig = null;
        hasHit = false;
    }

    private void CheckHit()
    {
        if (hitOncePerWindow && hasHit)
            return;

        if (detectionCenter == null)
            return;

        int count = Physics.OverlapSphereNonAlloc(detectionCenter.position, detectionRadius, hits, playerLayer);
        if (count <= 0)
            return;

        for (int i = 0; i < count; i++)
        {
            var hit = hits[i];
            if (!hit)
                continue;

            // Ignore perfect dodge collider.
            if (hit.CompareTag("PerfectDodgeCollider"))
                continue;

            var playerCombat = hit.GetComponentInParent<PlayerCombatController>();
            if (playerCombat == null)
                continue;

            playerCombat.PlayerOnHit(currentConfig, transform);
            hasHit = true;
            if (hitOncePerWindow)
                break;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (detectionCenter == null)
            return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(detectionCenter.position, detectionRadius);
    }
}
