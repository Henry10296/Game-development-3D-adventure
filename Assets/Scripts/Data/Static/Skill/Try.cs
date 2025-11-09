using UnityEngine;

public class Try : SkillBase
{
    public Try(SkillData data, PlayerController player,PlayerRuntimeStat playerStat) : base(data, player,playerStat) { }

    public override void Execute()
    {
        Debug.Log("Try Skill Executed");

        if (Data.effectPrefab == null || player == null)
        {
            Debug.LogWarning($"[RangedSkill] {Data.skillName}: 缺少特效预制体或 player 未指定。");
            return;
        }

        //发射点修正：头部或胸口位置
        Vector3 firePoint = player.transform.position + Vector3.up * 1.2f;

        // 生成投射物
        GameObject projectileObj = GameObject.Instantiate(
            Data.effectPrefab,
            firePoint,
            player.transform.rotation
        );

        // 防止生成时与角色物理冲突
        Collider projCol = projectileObj.GetComponent<Collider>();
        Collider playerCol = player.GetComponent<Collider>();
        if (projCol != null && playerCol != null)
            Physics.IgnoreCollision(projCol, playerCol, true);

        // 配置投射物参数
        Projectile projectile = projectileObj.GetComponent<Projectile>();
        if (projectile != null)
        {
            projectile.damage = Data.damage;
            projectile.speed = 15f;
            projectile.lifetime = Data.range / projectile.speed + 0.5f;

            // 关键：确保沿着玩家朝向飞行
            projectile.direction = player.transform.forward;
        }

        //PlayerStat.pneuma -= 10;
        Debug.Log($"[Skill] {Data.skillName} 发射投射物 at {firePoint}");
    }
}