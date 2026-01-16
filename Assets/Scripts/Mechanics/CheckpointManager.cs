using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance { get; private set; }

    private SaveData _pendingData;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ReachCheckpoint(Checkpoint checkpoint)
    {
        if (checkpoint == null)
            return;

        var sceneName = SceneManager.GetActiveScene().name;
        SaveSystem.SaveCheckpoint(checkpoint.RespawnPosition, checkpoint.RespawnRotation, sceneName);
    }

    public void RespawnFromCheckpoint()
    {
        if (!SaveSystem.HasCheckpoint())
        {
            Debug.LogWarning("No checkpoint to load.");
            return;
        }

        Time.timeScale = 1f;
        _pendingData = SaveSystem.ReadCheckpoint();
        if (_pendingData == null)
            return;

        var targetScene = _pendingData.scene.sceneName;
        if (string.IsNullOrEmpty(targetScene))
        {
            Debug.LogWarning("Checkpoint missing scene name.");
            return;
        }

        if (SceneManager.GetActiveScene().name != targetScene)
        {
            SceneManager.sceneLoaded += HandleSceneLoaded;
            SceneManager.LoadScene(targetScene);
            return;
        }

        StartCoroutine(ApplyWhenReady());
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        if (_pendingData == null)
            return;

        StartCoroutine(ApplyWhenReady());
    }

    private IEnumerator ApplyWhenReady()
    {
        float timeout = 2f;
        while (PlayerManager.Instance == null && timeout > 0f)
        {
            timeout -= Time.unscaledDeltaTime;
            yield return null;
        }

        SaveSystem.ApplyCheckpoint(_pendingData);
        _pendingData = null;
    }
}
