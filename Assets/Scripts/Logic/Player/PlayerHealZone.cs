using UnityEngine;

public class PlayerHealZone : MonoBehaviour
{
    [SerializeField] private float healPerSecond = 10f;
    [SerializeField] private float healOnEnter = 0f;
    [SerializeField] private string playerTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag))
            return;
        if (healOnEnter > 0f)
        {
            PlayerManager.Instance?.Heal(healOnEnter);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag(playerTag))
            return;
        if (healPerSecond <= 0f)
            return;
        PlayerManager.Instance?.Heal(healPerSecond * Time.deltaTime);
    }
}
