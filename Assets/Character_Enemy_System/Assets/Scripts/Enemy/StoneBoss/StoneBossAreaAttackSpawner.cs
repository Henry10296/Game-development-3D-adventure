using UnityEngine;

// Spawns a damage-over-time area in front of the boss.
public class StoneBossAreaAttackSpawner : MonoBehaviour
{
    [SerializeField] private GameObject areaPrefab;
    [SerializeField] private Vector3 localOffset = new Vector3(0f, 0f, 2f);

    [Header("Damage Over Time")]
    [SerializeField] private float duration = 5f;
    [SerializeField] private float tickInterval = 1f;
    [SerializeField] private float damagePerTick = 10f;
    [SerializeField] private bool usePlayerOnHit;

    public void SpawnArea()
    {
        if (areaPrefab == null)
            return;

        Vector3 spawnPos = transform.TransformPoint(localOffset);
        Quaternion spawnRot = transform.rotation;
        GameObject instance = Instantiate(areaPrefab, spawnPos, spawnRot);

        var areaDamage = instance.GetComponent<StoneBossAreaDamage>();
        if (areaDamage != null)
        {
            areaDamage.Init(transform, duration, tickInterval, damagePerTick, usePlayerOnHit);
        }
    }
}
