using UnityEngine;

public class TeachingPoint : MonoBehaviour
{
    public TutorialData tutorialData;
    private bool triggered;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            triggered = true;
            TeachingUIManager.Instance.ShowTeaching(tutorialData);
        }
    }
}