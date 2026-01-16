using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerSpawnPoint : MonoBehaviour
{
    [SerializeField] private string defaultSpawnId = "Default";
    [SerializeField] private bool persistAcrossScenes = true;

    private void Awake()
    {
        if (persistAcrossScenes)
            DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(MoveToSpawnPointNextFrame());
    }

    private IEnumerator MoveToSpawnPointNextFrame()
    {
        yield return null;

        string spawnId = SceneLoader.CurrentSpawnId;
        if (string.IsNullOrWhiteSpace(spawnId))
            spawnId = defaultSpawnId;

        SpawnPoint target = SpawnPoint.Find(spawnId);
        if (target == null)
            target = SpawnPoint.Find(defaultSpawnId);

        if (target == null)
            yield break;

        Transform t = transform;
        t.position = target.transform.position;
        t.rotation = target.transform.rotation;
    }
}
