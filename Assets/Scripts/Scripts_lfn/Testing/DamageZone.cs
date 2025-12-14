// using UnityEngine;
// using System.Collections.Generic;
//
// [RequireComponent(typeof(Collider))]
// public class DamageZone : MonoBehaviour
// {
//     [Header("Damage Settings")]
//     public float damageAmount = 10f;       // 每次伤害
//     public float damageCooldown = 1f;      // 同一目标的受伤冷却（秒）
//
//     [Header("Who to affect")]
//     public bool affectPlayers = true;
//     public bool affectEnemies = true;
//
//     [Tooltip("玩家物体的Tag")]
//     public string playerTag = "Player";
//     [Tooltip("敌人物体的Tag")]
//     public string enemyTag = "Enemy";
//
//     [Header("Optional Filter")]
//     public LayerMask targetLayers = ~0;    // 目标层过滤（默认全部）
//
//     // 针对每个目标的上次受伤时间（按InstanceID）
//     private readonly Dictionary<int, float> _lastHitTime = new Dictionary<int, float>();
//
//     private void Reset()
//     {
//         // 自动把 Collider 改为触发器
//         var col = GetComponent<Collider>();
//         col.isTrigger = true;
//     }
//
//     private void OnTriggerEnter(Collider other)
//     {
//         TryDamage(other);
//     }
//
//     private void OnTriggerStay(Collider other)
//     {
//         // 停留时每个目标按冷却间隔持续受伤
//         TryDamage(other);
//     }
//
//     private void TryDamage(Collider other)
//     {
//         // 层过滤
//         if ((targetLayers.value & (1 << other.gameObject.layer)) == 0) return;
//
//         // 判断对象类型（玩家 or 敌人）
//         bool isPlayer = affectPlayers && other.CompareTag(playerTag);
//         bool isEnemy  = affectEnemies && other.CompareTag(enemyTag);
//
//         if (!isPlayer && !isEnemy)
//         {
//             // 有些敌人/玩家的碰撞器在子物体上，父物体才有Tag；向上再确认一次
//             var root = other.transform.root;
//             if (root != null)
//             {
//                 isPlayer = affectPlayers && root.CompareTag(playerTag);
//                 isEnemy  = affectEnemies && root.CompareTag(enemyTag);
//             }
//         }
//
//         if (!isPlayer && !isEnemy) return;
//
//         // 冷却检查（按“有生命脚本的主体”来记录，而不是子碰撞器）
//         var targetGO = other.attachedRigidbody ? other.attachedRigidbody.gameObject : other.gameObject;
//         var host = GetHealthHost(targetGO);
//
//         if (host == null) return; // 没有生命脚本就不处理
//
//         int id = host.GetInstanceID();
//         float lastTime = _lastHitTime.TryGetValue(id, out var t) ? t : -999f;
//         if (Time.time - lastTime < damageCooldown) return;
//
//         // 先尝试玩家Health
//         var health = host.GetComponent<Health>() ?? host.GetComponentInParent<Health>();
//         if (health != null)
//         {
//             health.TakeDamage(damageAmount);
//             _lastHitTime[id] = Time.time;
//             // Debug.Log($"[DamageZone] {host.name} (Player) -{damageAmount}, HP={health.CurrentHealth}");
//             return;
//         }
//
//         // 再尝试敌人EnemyHealth
//         var enemyHealth = host.GetComponent<EnemyHealth>() ?? host.GetComponentInParent<EnemyHealth>();
//         if (enemyHealth != null)
//         {
//             enemyHealth.TakeDamage(damageAmount);
//             _lastHitTime[id] = Time.time;
//             // Debug.Log($"[DamageZone] {host.name} (Enemy) -{damageAmount}, HP={enemyHealth.CurrentHealth}");
//             return;
//         }
//     }
//
//     /// <summary>
//     /// 返回真正挂生命脚本的“主体”GameObject（尽量往上找）
//     /// </summary>
//     private GameObject GetHealthHost(GameObject start)
//     {
//         // 自身/父级查找 Health 或 EnemyHealth
//         var h = start.GetComponent<Health>() ?? start.GetComponentInParent<Health>();
//         if (h != null) return h.gameObject;
//
//         var eh = start.GetComponent<EnemyHealth>() ?? start.GetComponentInParent<EnemyHealth>();
//         if (eh != null) return eh.gameObject;
//
//         // 再尝试根节点（有些碰撞只在子层）
//         var root = start.transform.root;
//         if (root == null || root.gameObject == start) return null;
//
//         h = root.GetComponent<Health>();
//         if (h != null) return h.gameObject;
//
//         eh = root.GetComponent<EnemyHealth>();
//         if (eh != null) return eh.gameObject;
//
//         return null;
//     }
// }
