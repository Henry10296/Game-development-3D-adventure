using System.Collections;
using UnityEngine;


public class Try : SkillBase
{
    public Try(SkillData data, MonoBehaviour player, PlayerRuntimeStat playerStat) : base(data, player, playerStat) { }
    public override void Execute()
    {
      // 延迟
        if (player != null)
            player.StartCoroutine(FireWithDelay(0.4f));
    }

  
        private IEnumerator FireWithDelay(float delay)
        {
            yield return new WaitForSeconds(delay);

            if (Data.effectPrefab == null || player == null)
            {
                Debug.LogWarning($"[RangedSkill] {Data.skillName}: 缺少特效预制体或 player 未指定。");
                yield break;
            }

            Vector3 firePoint = player.transform.position + Vector3.up * 1.2f
                +player.transform.forward * 1.2f;

            GameObject projectileObj = GameObject.Instantiate(
                Data.effectPrefab,
                firePoint,
                player.transform.rotation
            );

            projectileObj.transform.rotation = player.transform.rotation;
            projectileObj.transform.Rotate(0f, 180f, 0f, Space.Self);

            Rigidbody rb = projectileObj.GetComponent<Rigidbody>();
            if (rb == null)
            {
                rb = projectileObj.AddComponent<Rigidbody>();
                rb.useGravity = false;
                rb.isKinematic = true;
            }

            Collider projCol = projectileObj.GetComponent<Collider>();
            if (projCol == null)
            {
                projCol = projectileObj.AddComponent<MeshCollider>();
                projCol.isTrigger = true;
            }
                

            Collider playerCol = player.GetComponent<Collider>();
            if (projCol != null && playerCol != null)
                Physics.IgnoreCollision(projCol, playerCol, true);

            Projectile projectile = projectileObj.AddComponent<Projectile>();
            if (projectile != null)
            {
                projectile.damage = Data.damage;
                projectile.speed = 12f;
                projectile.lifetime = Data.range / projectile.speed + 0.5f;
                projectile.direction = player.transform.forward;
                projectile.hitEffect = Data.hiteffectPrefab;
            }

            Debug.Log($"[Skill] {Data.skillName} 发射投射物 at {firePoint}");
        }
    
}
