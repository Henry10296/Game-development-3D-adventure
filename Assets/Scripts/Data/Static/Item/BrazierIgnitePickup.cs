using System;
using UnityEngine;

public class BrazierIgnitePickup : MonoBehaviour
{
    public static event Action<BrazierIgnitePickup> OnBrazierIgnited;

    [Header("Interaction")]
    [SerializeField] private float interactRange = 2f;
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    [Header("Fire Object")]
    [SerializeField] private GameObject fireObject;

    [Header("Quest Item (Optional)")]
    [SerializeField] private Item questItem;
    [SerializeField] private int questItemAmount = 1;

    private Transform player;
    private bool hasIgnited;
    public bool HasIgnited => hasIgnited;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (fireObject != null)
        {
            fireObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (hasIgnited || player == null)
        {
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance > interactRange)
        {
            return;
        }

        if (Input.GetKeyDown(interactKey))
        {
            Ignite();
        }
    }

    private void Ignite()
    {
        hasIgnited = true;

        if (fireObject != null)
        {
            fireObject.SetActive(true);
        }

        OnBrazierIgnited?.Invoke(this);

        if (QuestManager.Instance != null && questItem != null)
        {
            QuestManager.Instance.OnItemCollected(questItem, questItemAmount);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}
