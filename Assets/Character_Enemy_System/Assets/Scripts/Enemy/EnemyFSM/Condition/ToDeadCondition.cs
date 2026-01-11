using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ToDeadCondition", menuName = "StateMachine/Condition/ToDeadCondition")]
public class ToDeadCondition : ConditionSO
{
    private EnemyHealth enemyHealth;

    public override void Init(StateMachineSystem stateSystem)
    {
        base.Init(stateSystem);
        enemyHealth = stateSystem.GetComponent<EnemyHealth>();
    }

    public override bool ConditionSetUp()
    {
        if (enemyHealth != null)
        {
            return enemyHealth.CurrentHealth <= 0;
        }
        return enemyParameter.health <= 0;
    }
}
