using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class ScenePlayerPrefab
{
    public string sceneName;
    public GameObject playerPrefab;
}

public class PlayerSceneSpawner : MonoBehaviour
{
    [SerializeField] private List<ScenePlayerPrefab> scenePrefabs = new();
    [SerializeField] private GameObject defaultPlayerPrefab;
    [SerializeField] private bool replaceExistingPlayer = true;

    private static PlayerSceneSpawner _instance;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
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
        var prefab = ResolvePrefab(scene.name);
        if (prefab == null)
        {
            return;
        }

        var existing = FindObjectOfType<PlayerManager>();
        if (existing != null)
        {
            if (replaceExistingPlayer)
            {
                Destroy(existing.gameObject);
            }
            else
            {
                return;
            }
        }

        var spawnPoint = FindObjectOfType<PlayerSpawnPoint>();
        var position = spawnPoint != null ? spawnPoint.transform.position : Vector3.zero;
        var rotation = spawnPoint != null ? spawnPoint.transform.rotation : Quaternion.identity;

        Instantiate(prefab, position, rotation);
    }

    private GameObject ResolvePrefab(string sceneName)
    {
        for (int i = 0; i < scenePrefabs.Count; i++)
        {
            var entry = scenePrefabs[i];
            if (entry != null && entry.sceneName == sceneName)
            {
                return entry.playerPrefab;
            }
        }

        return defaultPlayerPrefab;
    }
}
