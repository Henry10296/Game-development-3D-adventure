using UnityEngine;

public class EndGameTrigger : MonoBehaviour
{
    [SerializeField] private EnemyHealth targetHealth;
    [SerializeField] private string endSceneName = "EndScene";
    [SerializeField] private float fadeDuration = 1.8f;
    [SerializeField] private Color fadeColor = Color.black;

    private bool _triggered;

    private void Awake()
    {
        if (targetHealth == null)
        {
            targetHealth = GetComponentInParent<EnemyHealth>();
        }
    }

    private void OnEnable()
    {
        if (targetHealth != null)
        {
            targetHealth.OnDied += HandleDied;
        }
        else
        {
            Debug.LogWarning("[EndGameTrigger] EnemyHealth not found.", this);
        }
    }

    private void OnDisable()
    {
        if (targetHealth != null)
        {
            targetHealth.OnDied -= HandleDied;
        }
    }

    private void HandleDied()
    {
        if (_triggered)
        {
            return;
        }

        _triggered = true;
        EndGameFlow.Begin(endSceneName, fadeDuration, fadeColor);
    }
}
