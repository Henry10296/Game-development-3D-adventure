using System.Collections.Generic;
using UnityEngine;

public class EnemyCombatBgmGate : MonoBehaviour
{
    [Header("State Machine")]
    [SerializeField] private StateMachineSystem stateMachineSystem;
    [SerializeField] private List<StateActionSO> combatStates = new List<StateActionSO>();
    [SerializeField] private List<string> combatStateTypeNames = new List<string>();

    [Header("BGM")]
    [SerializeField] private AudioConfig combatBgm;
    [SerializeField] private AudioClip combatClip;
    [SerializeField, Range(0f, 1f)] private float combatClipVolume = 1f;
    [SerializeField] private bool combatClipLoop = true;
    [SerializeField] private float stopBgmDelay = 5f;
    [SerializeField] private float stopBgmFadeOut = 1f;

    private EnemyHealth enemyHealth;
    private StateActionSO lastState;
    private bool hasPlayed;
    private Coroutine stopBgmCoroutine;
    private AudioConfig runtimeConfig;

    private void Awake()
    {
        if (stateMachineSystem == null)
            stateMachineSystem = GetComponent<StateMachineSystem>();
        enemyHealth = GetComponent<EnemyHealth>();
    }

    private void OnEnable()
    {
        if (enemyHealth != null)
            enemyHealth.OnDied += HandleDied;
    }

    private void OnDisable()
    {
        if (enemyHealth != null)
            enemyHealth.OnDied -= HandleDied;
    }

    private void Update()
    {
        if (stateMachineSystem == null || hasPlayed)
            return;

        var current = stateMachineSystem.currentState;
        if (current == null || current == lastState)
            return;

        lastState = current;
        if (IsCombatState(current))
        {
            var config = GetBgmConfig();
            if (config != null)
                AudioSystem.Instance?.PlayBGM(config, true);
            hasPlayed = true;
        }
    }

    private bool IsCombatState(StateActionSO state)
    {
        if (combatStates.Count > 0 && combatStates.Contains(state))
            return true;

        if (combatStateTypeNames.Count > 0)
        {
            string typeName = state.GetType().Name;
            for (int i = 0; i < combatStateTypeNames.Count; i++)
            {
                if (typeName == combatStateTypeNames[i])
                    return true;
            }
        }

        return false;
    }

    private void HandleDied()
    {
        if (GetBgmConfig() == null || AudioSystem.Instance == null)
            return;

        if (stopBgmCoroutine != null)
            StopCoroutine(stopBgmCoroutine);

        stopBgmCoroutine = StartCoroutine(IE_StopBgmAfterDelay());
    }

    private System.Collections.IEnumerator IE_StopBgmAfterDelay()
    {
        if (stopBgmDelay > 0f)
            yield return new WaitForSecondsRealtime(stopBgmDelay);

        AudioSystem.Instance.StopBGM(stopBgmFadeOut);
    }

    private AudioConfig GetBgmConfig()
    {
        if (combatBgm != null)
            return combatBgm;

        if (combatClip == null)
            return null;

        if (runtimeConfig == null)
        {
            runtimeConfig = ScriptableObject.CreateInstance<AudioConfig>();
            runtimeConfig.clip = combatClip;
            runtimeConfig.volume = combatClipVolume;
            runtimeConfig.loop = combatClipLoop;
        }

        return runtimeConfig;
    }
}
