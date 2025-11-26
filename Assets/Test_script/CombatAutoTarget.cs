using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 独立的自动锁敌系统
/// 职责：负责在场景中寻找符合条件的最佳攻击目标，提供目标信息给控制器。
/// 遵循单一职责原则，不包含具体的移动或攻击逻辑。
/// </summary>
public class CombatAutoTarget : MonoBehaviour
{


    private float scanRadius = 10f;


    private LayerMask enemyLayer;


    private LayerMask obstacleLayer;



    private float fieldOfView = 160f;

    [Header("性能优化 (Performance)")]

    private int maxTargetsBuffer = 20;

    // 非托管物理查询的缓冲区，避免GC
    private Collider _overlapBuffer;

    // 缓存自身的Transform组件，微小的性能优化
    private Transform _playerTransform;

    private void Awake()
    {
        _playerTransform = transform;
        // 初始化缓冲区，生命周期内只分配一次内存
        _overlapBuffer = new Collider;
    }

    /// <summary>
    /// 获取当前最佳的攻击目标
    /// </summary>
    /// <returns>目标Transform，如果没有找到则返回null</returns>
    public Transform GetNearestEnemy()
    {
        // 1. 物理重叠检测 (Broadphase)
        // 使用 NonAlloc 版本避免垃圾回收
        int hitCount = Physics.OverlapSphereNonAlloc(_playerTransform.position, scanRadius, _overlapBuffer, enemyLayer);

        Transform bestTarget = null;
        float minDistanceSqr = Mathf.Infinity; // 使用距离平方进行比较
        Vector3 currentPos = _playerTransform.position;
        Vector3 currentForward = _playerTransform.forward;

        // 2. 遍历结果集 (Narrowphase)
        for (int i = 0; i < hitCount; i++)
        {
            Collider col = _overlapBuffer[i];

            // 跳过自身（防止Layer设置错误导致检测到自己）
            if (col.transform == _playerTransform) continue;

            // 计算向量
            Vector3 directionToTarget = col.transform.position - currentPos;
            float distanceSqr = directionToTarget.sqrMagnitude;

            // 3. 距离筛选：如果比当前找到的更远，直接跳过
            if (distanceSqr > minDistanceSqr) continue;

            // 4. 角度筛选 (Field of View)
            // 将方向向量投影到水平面，避免高度差影响角度判断
            Vector3 flatDirection = new Vector3(directionToTarget.x, 0, directionToTarget.z).normalized;
            float angle = Vector3.Angle(currentForward, flatDirection);

            if (angle > fieldOfView * 0.5f) continue; // 超出视野范围

            // 5. 视线遮挡检测 (Line of Sight)
            // 从身体中心（假设高度1米）发射射线，避免打到地板
            Vector3 rayOrigin = currentPos + Vector3.up * 1.0f;
            Vector3 rayTarget = col.transform.position + Vector3.up * 1.0f;

            // 如果射线打到了障碍物层，且障碍物不是目标本身，则视为被遮挡
            if (Physics.Linecast(rayOrigin, rayTarget, out RaycastHit hitInfo, obstacleLayer))
            {
                if (hitInfo.transform != col.transform) continue;
            }

            // 6. 更新最佳目标
            minDistanceSqr = distanceSqr;
            bestTarget = col.transform;
        }

        return bestTarget;
    }

    /// <summary>
    /// 辅助方法：计算面向目标的旋转四元数
    /// 自动处理了Y轴锁定，防止角色倾斜
    /// </summary>
    public Quaternion CalculateTargetRotation(Transform target)
    {
        if (target == null) return _playerTransform.rotation;

        Vector3 direction = target.position - _playerTransform.position;
        direction.y = 0; // 锁定Y轴，只在水平面旋转

        // 防止重叠时向量为零导致的报错
        if (direction.sqrMagnitude < 0.001f) return _playerTransform.rotation;

        return Quaternion.LookRotation(direction);
    }

    // Editor调试辅助线
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0, 0.3f);
        Gizmos.DrawWireSphere(transform.position, scanRadius);

        // 绘制FOV扇形示意线
        Vector3 leftRay = Quaternion.Euler(0, -fieldOfView * 0.5f, 0) * transform.forward;
        Vector3 rightRay = Quaternion.Euler(0, fieldOfView * 0.5f, 0) * transform.forward;
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position, leftRay * scanRadius);
        Gizmos.DrawRay(transform.position, rightRay * scanRadius);
    }
}