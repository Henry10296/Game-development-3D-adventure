using UnityEngine;

public class TestManager : MonoBehaviour
{
    public EnemyHealth _enemyHealth;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            PlayerManager.Instance.Damage(5000);
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            _enemyHealth.TakeDamage(5000);
        }
    }
}
