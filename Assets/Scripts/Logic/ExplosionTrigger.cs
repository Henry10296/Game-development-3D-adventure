using System.Collections.Generic;
using UnityEngine;

public class ExplosionTrigger : MonoBehaviour
{
    [Header("Trigger Settings")]
    [SerializeField] private string targetTag = "Player";
    [SerializeField] private bool triggerOnce = true;

    [Header("Explosion")]
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private Vector3 explosionOffset = Vector3.zero;

    [Header("Targets To Destroy")]
    [SerializeField] private List<GameObject> targets = new List<GameObject>();
    [SerializeField] private bool destroyTriggerObject = false;

    private bool _triggered;

    private void OnTriggerEnter(Collider other)
    {
        if (_triggered && triggerOnce)
            return;

        if (!string.IsNullOrEmpty(targetTag) && !other.CompareTag(targetTag))
            return;

        _triggered = true;

        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position + explosionOffset, Quaternion.identity);
        }

        for (int i = 0; i < targets.Count; i++)
        {
            if (targets[i] != null)
                Destroy(targets[i]);
        }

        if (destroyTriggerObject)
            Destroy(gameObject);
    }
}
