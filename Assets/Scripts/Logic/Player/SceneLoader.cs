using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneLoader
{
    public static string CurrentSpawnId { get; private set; }

    public static void Load(string sceneName, string spawnId)
    {
        CurrentSpawnId = spawnId;
        SceneManager.LoadScene(sceneName);
    }
}
