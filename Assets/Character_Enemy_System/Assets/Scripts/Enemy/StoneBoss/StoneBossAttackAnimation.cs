using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Weaponless attack animation events for Stone boss.
public class StoneBossAttackAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private EnemyCombatController enemyCombatController;
    [SerializeField] private StoneBossAttackDetection attackDetection;
    [SerializeField] private Transform enemyTransform;
    [SerializeField] private AudioSource audioSource;

    [Header("Ability Configs")]
    [SerializeField] private List<AbilityConfig> abilityConfigs = new List<AbilityConfig>();
    [SerializeField] private AbilityConfig currentAbilityConfig;

    private void Start()
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (enemyCombatController == null) enemyCombatController = GetComponent<EnemyCombatController>();
        if (attackDetection == null) attackDetection = GetComponent<StoneBossAttackDetection>();
        if (enemyTransform == null) enemyTransform = transform;
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    // Animation event entry point.
    public void OnAttackAnimationEnter(int count)
    {
        if (abilityConfigs == null || abilityConfigs.Count == 0)
            return;

        if (!(animator.GetCurrentAnimatorStateInfo(0).IsTag("Ability") ||
              animator.GetCurrentAnimatorStateInfo(0).IsTag("GSAbility") ||
              animator.GetCurrentAnimatorStateInfo(0).IsTag("Attack")))
            return;

        int currentAbilityID = count / 10;
        int configIndex = count % 10;

        currentAbilityConfig = GetAbilityConfigByID(currentAbilityID);
        if (currentAbilityConfig == null)
            return;

        enemyCombatController.SetCurrentAbilityConfig(currentAbilityConfig);
        enemyCombatController.SetAttackConfigCount(configIndex);

        AttackDetectionEvent(configIndex);
        PlayClipEvent(configIndex);
        PlayFXEvent(configIndex);
    }

    private void AttackDetectionEvent(int count)
    {
        if (attackDetection == null || currentAbilityConfig == null)
            return;
        if (count >= currentAbilityConfig.detectionConfigs.Length)
            return;

        var config = currentAbilityConfig.detectionConfigs[count];
        attackDetection.StartAttacking(config);
        StartCoroutine(IE_AttackDetectionCount(config.detectionTime));
    }

    private IEnumerator IE_AttackDetectionCount(float timer)
    {
        while (timer > 0f)
        {
            yield return null;
            timer -= Time.deltaTime;
        }
        if (attackDetection != null)
            attackDetection.EndAttacking();
    }

    private void PlayFXEvent(int count)
    {
        if (currentAbilityConfig == null)
            return;
        if (count >= currentAbilityConfig.fxConfigs.Length)
            return;
        StartCoroutine(IE_FXCount(currentAbilityConfig.fxConfigs[count]));
    }

    private IEnumerator IE_FXCount(EnemyFXConfig fxConfig)
    {
        float timer = fxConfig.startTime;
        while (timer > 0f)
        {
            yield return null;
            timer -= Time.deltaTime;
        }

        if (!string.IsNullOrEmpty(fxConfig.FXName))
        {
            Vector3 fxPosition = enemyTransform.forward * fxConfig.position.z +
                                 enemyTransform.up * fxConfig.position.y +
                                 enemyTransform.right * fxConfig.position.x;
            FXManager.Instance.PlayOneFX(fxConfig, fxPosition + transform.position,
                fxConfig.rotation + transform.eulerAngles, fxConfig.scale);
        }
    }

    private void PlayClipEvent(int count)
    {
        if (currentAbilityConfig == null)
            return;
        if (count >= currentAbilityConfig.clipConfigs.Length)
            return;
        StartCoroutine(IE_ClipCount(currentAbilityConfig.clipConfigs[count]));
    }

    private IEnumerator IE_ClipCount(EnemyClipConfig clipConfig)
    {
        float timer = clipConfig.startTime;
        while (timer > 0f)
        {
            yield return null;
            timer -= Time.deltaTime;
        }

        if (clipConfig.audioClip != null && audioSource != null)
            audioSource.PlayOneShot(clipConfig.audioClip, clipConfig.volume);
    }

    private AbilityConfig GetAbilityConfigByID(int abilityID)
    {
        for (int i = 0; i < abilityConfigs.Count; i++)
        {
            if (abilityConfigs[i].abilityID == abilityID)
                return abilityConfigs[i];
        }
        return null;
    }
}
