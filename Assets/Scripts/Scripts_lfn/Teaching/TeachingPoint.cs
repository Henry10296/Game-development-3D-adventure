using UnityEngine;

public class TeachingPoint : MonoBehaviour
{
    public TeachingData teachingData;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        if (other.CompareTag("Player"))
        {
            hasTriggered = true;
            TeachingUIManager.Instance.ShowTeaching(teachingData);
        }
    }
}