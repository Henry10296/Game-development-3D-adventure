using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackDetectionArea : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private LayerMask targetLayer;
    [SerializeField] private Transform attackOrigin;
    [SerializeField] private Vector3 boxHalfExtents = new Vector3(1f, 1f, 1f);
    [SerializeField] private Vector3 boxOffset = new Vector3(0f, 0f, 1f);
    [SerializeField] private float hitInterval = 0.05f;
    [SerializeField] private bool drawGizmos = true;

    private EnemyCombatController enemyCombatController;
    private readonly Collider[] hitResults = new Collider[8];
    private readonly HashSet<int> hitIds = new HashSet<int>();
    private bool isAttacking;
    private float hitTimer;

    private void Awake()
    {
        enemyCombatController = GetComponent<EnemyCombatController>();
        if (attackOrigin == null)
        {
            attackOrigin = transform;
        }
    }

    private void FixedUpdate()
    {
        if (!isAttacking)
        {
            hitTimer = 0f;
            return;
        }

        hitTimer += Time.fixedDeltaTime;
        if (hitTimer < hitInterval)
        {
            return;
        }

        hitTimer = 0f;
        DoHitCheck();
    }

    public void StartAttacking()
    {
        isAttacking = true;
        hitIds.Clear();
        hitTimer = 0f;
    }

    public void EndAttacking()
    {
        isAttacking = false;
        hitIds.Clear();
    }

    private void DoHitCheck()
    {
        if (enemyCombatController == null || attackOrigin == null)
        {
            return;
        }

        Vector3 center = attackOrigin.position + attackOrigin.rotation * boxOffset;
        int count = Physics.OverlapBoxNonAlloc(
            center,
            boxHalfExtents,
            hitResults,
            attackOrigin.rotation,
            targetLayer,
            QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
        {
            Collider target = hitResults[i];
            if (target == null)
            {
                continue;
            }

            int id = target.GetInstanceID();
            if (hitIds.Contains(id))
            {
                continue;
            }

            hitIds.Add(id);
            enemyCombatController.HitPlayer(target);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!drawGizmos)
        {
            return;
        }

        Transform origin = attackOrigin != null ? attackOrigin : transform;
        Vector3 center = origin.position + origin.rotation * boxOffset;
        Gizmos.color = Color.red;
        Gizmos.matrix = Matrix4x4.TRS(center, origin.rotation, Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, boxHalfExtents * 2f);
    }
}
