using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneTransition
{
    public static string TargetSpawnId;
    public static string TargetSceneName;

    public static void Teleport(string sceneName, string spawnId)
    {
        TargetSceneName = sceneName;
        TargetSpawnId = spawnId;
        SceneManager.LoadScene(sceneName);
    }
}
