using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using Unity.VisualScripting;
using UnityEngine;

public class PerfectDodge : MonoBehaviour
{
    [SerializeField] private PlayerCombatController playerCombatController;
    private bool canTriggerPerfectDodge;

    private void Start()
    {
        canTriggerPerfectDodge = true;
    }

    public void PerfectDodgeInterface()
    {
        if (playerCombatController == null)
        {
            Debug.LogWarning("[PerfectDodge] playerCombatController is null.");
            return;
        }

        if (canTriggerPerfectDodge)
        {
            //执行完美闪避的逻辑
            Debug.Log("[PerfectDodge] Triggered.");
            canTriggerPerfectDodge = false;
            
            playerCombatController.PerfectDodge();
            StartCoroutine(IE_CanPerfectDodgeTimeCount(playerCombatController.GetCanPerfectDodgeTime()));
        }
        else
        {
            Debug.Log("[PerfectDodge] Blocked by cooldown window.");
        }
    }

    IEnumerator IE_CanPerfectDodgeTimeCount(float duration)
    {
        yield return new WaitForSecondsRealtime(duration);
        canTriggerPerfectDodge = true;
    }
}
