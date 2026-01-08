using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Area damage over time for Stone boss skills.
public class StoneBossAreaDamage : MonoBehaviour
{
    [SerializeField] private float duration = 5f;
    [SerializeField] private float tickInterval = 1f;
    [SerializeField] private float damagePerTick = 10f;
    [SerializeField] private bool usePlayerOnHit;

    private readonly HashSet<PlayerCombatController> players = new HashSet<PlayerCombatController>();
    private Transform attacker;

    public void Init(Transform attacker, float duration, float tickInterval, float damagePerTick, bool usePlayerOnHit)
    {
        this.attacker = attacker;
        this.duration = duration;
        this.tickInterval = tickInterval;
        this.damagePerTick = damagePerTick;
        this.usePlayerOnHit = usePlayerOnHit;
    }

    private void OnEnable()
    {
        StartCoroutine(IE_TickDamage());
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PerfectDodgeCollider"))
            return;

        var playerCombat = other.GetComponentInParent<PlayerCombatController>();
        if (playerCombat != null)
            players.Add(playerCombat);
    }

    private void OnTriggerExit(Collider other)
    {
        var playerCombat = other.GetComponentInParent<PlayerCombatController>();
        if (playerCombat != null)
            players.Remove(playerCombat);
    }

    private IEnumerator IE_TickDamage()
    {
        float remaining = duration;
        while (remaining > 0f)
        {
            if (players.Count > 0)
            {
                ApplyDamage();
            }

            yield return new WaitForSeconds(tickInterval);
            remaining -= tickInterval;
        }

        Destroy(gameObject);
    }

    private void ApplyDamage()
    {
        foreach (var playerCombat in players)
        {
            if (playerCombat == null)
                continue;

            if (usePlayerOnHit && attacker != null)
            {
                var config = new EnemyAttackDetectionConfig
                {
                    damage = Mathf.RoundToInt(damagePerTick),
                    detectionTime = 0f
                };
                playerCombat.PlayerOnHit(config, attacker);
            }
            else if (PlayerManager.Instance != null)
            {
                PlayerManager.Instance.Damage(damagePerTick);
            }
        }
    }
}
