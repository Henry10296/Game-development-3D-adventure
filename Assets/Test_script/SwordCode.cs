using UnityEngine;

public class SwordCode : MonoBehaviour
{
    public float giveDamage = 10f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("KnightAI"))
        {
            KnightEnemyAI knightAI = other.gameObject.GetComponent<KnightEnemyAI>();
            if (knightAI != null)
            {
                knightAI.TakeDamage(giveDamage);
            }
        }
    }
}
