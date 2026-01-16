using UnityEngine;

public class SceneTransitionTrigger : MonoBehaviour
{
    [SerializeField] private string sceneName;
    [SerializeField] private string spawnId = "Default";
    [SerializeField] private bool loadNextFromBuildSettings = true;
    [SerializeField] private bool requirePlayerTag = true;
    [SerializeField] private string playerTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
        if (requirePlayerTag && !other.CompareTag(playerTag))
            return;
        if (loadNextFromBuildSettings)
        {
            int currentIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
            int nextIndex = currentIndex + 1;
            if (nextIndex < UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings)
            {
                string nextPath = UnityEngine.SceneManagement.SceneUtility.GetScenePathByBuildIndex(nextIndex);
                string nextName = System.IO.Path.GetFileNameWithoutExtension(nextPath);
                if (!string.IsNullOrWhiteSpace(nextName))
                    SceneLoader.Load(nextName, spawnId);
            }
            return;
        }

        if (!string.IsNullOrWhiteSpace(sceneName))
            SceneLoader.Load(sceneName, spawnId);
    }
}
