using UnityEngine;

public class SimpleEnemyDamageReceiver : MonoBehaviour
{
    [SerializeField] private EnemyHealth enemyHealth;
    [SerializeField] private bool canBeHit = true;
    [SerializeField] private float hitCooldown = 0.2f;
    private float lastHitTime = -999f;

    private void Awake()
    {
        if (!enemyHealth)
        {
            enemyHealth = GetComponent<EnemyHealth>();
        }
        if (!enemyHealth)
        {
            enemyHealth = GetComponentInParent<EnemyHealth>();
        }
        if (!enemyHealth)
        {
            Debug.LogWarning($"[SimpleEnemyDamageReceiver] EnemyHealth not found on {name}");
        }
    }

    public void ApplyDamage(ComboInteractionConfig interactionConfig, Transform attacker)
    {
        if (!canBeHit || enemyHealth == null || interactionConfig == null)
            return;
        if (Time.time - lastHitTime < hitCooldown)
            return;

        int damage = interactionConfig.healthDamage + Random.Range(-10, 10);
        Debug.Log($"[SimpleEnemyDamageReceiver] ApplyDamage {damage} to {enemyHealth.name}");
        enemyHealth.TakeDamage(damage);
        lastHitTime = Time.time;
    }
}
