using System.Reflection;
using UnityEngine;

// Keeps legacy weapon-based scripts safe while running a weaponless Stone boss.
public class StoneBossWeaponlessAdapter : MonoBehaviour
{
    [Header("Fallback Check Point")]
    [SerializeField] private Transform fallbackCheckPoint;
    [SerializeField] private float dummyColliderRadius = 0.1f;

    private EnemyAttackDetection enemyAttackDetection;
    private EnemySwapWeapon enemySwapWeapon;

    private void Awake()
    {
        enemyAttackDetection = GetComponent<EnemyAttackDetection>();
        enemySwapWeapon = GetComponent<EnemySwapWeapon>();

        if (enemyAttackDetection != null)
            EnsureAttackCheckPoints(enemyAttackDetection);

        if (enemySwapWeapon == null)
        {
            enemySwapWeapon = gameObject.AddComponent<EnemySwapWeapon>();
        }

        if (enemySwapWeapon != null)
            EnsureDummyWeapon(enemySwapWeapon);
    }

    private void Start()
    {
        // Force weaponless mode after EnemyAttackDetection.Start runs.
        if (enemyAttackDetection != null)
            enemyAttackDetection.weaponType = E_WeaponType.Empty;
    }

    private void EnsureAttackCheckPoints(EnemyAttackDetection detection)
    {
        if (fallbackCheckPoint == null)
        {
            var go = new GameObject("WeaponlessCheckPoint");
            go.transform.SetParent(transform, false);
            fallbackCheckPoint = go.transform;
        }

        if (detection.katanaCheckPoints == null || detection.katanaCheckPoints.Length == 0)
            detection.katanaCheckPoints = new[] { fallbackCheckPoint };
        if (detection.greatSwordCheckPoints == null || detection.greatSwordCheckPoints.Length == 0)
            detection.greatSwordCheckPoints = new[] { fallbackCheckPoint };
    }

    private void EnsureDummyWeapon(EnemySwapWeapon swapWeapon)
    {
        var dummyRoot = new GameObject("WeaponlessWeaponRoot");
        dummyRoot.transform.SetParent(transform, false);
        dummyRoot.SetActive(false);

        var dummyColliderGo = new GameObject("WeaponlessWeaponCollider");
        dummyColliderGo.transform.SetParent(dummyRoot.transform, false);
        var dummyCollider = dummyColliderGo.AddComponent<SphereCollider>();
        dummyCollider.isTrigger = true;
        dummyCollider.radius = dummyColliderRadius;

        var dummyWeapon = new WeaponConfig
        {
            weaponName = "None",
            weaponType = E_WeaponType.Empty,
            weaponInHand = dummyRoot,
            weaponOnBack = dummyRoot,
            weaponCollider = dummyCollider
        };

        // Use reflection to set private serialized fields without touching original scripts.
        var type = typeof(EnemySwapWeapon);
        type.GetField("weapons", BindingFlags.NonPublic | BindingFlags.Instance)
            ?.SetValue(swapWeapon, new[] { dummyWeapon });
        type.GetField("currentActiveWeapon", BindingFlags.NonPublic | BindingFlags.Instance)
            ?.SetValue(swapWeapon, dummyWeapon);
    }
}
