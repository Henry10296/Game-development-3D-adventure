using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerSpawnResolver : MonoBehaviour
{
    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (PlayerSingletonMarker.Instance == null)
            return;

        var player = PlayerSingletonMarker.Instance.transform;
        var spawn = FindSpawn(SceneTransition.TargetSpawnId);
        if (spawn == null)
            return;

        var cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        var rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = spawn.transform.position;
            rb.rotation = spawn.transform.rotation;
        }
        else
        {
            player.position = spawn.transform.position;
            player.rotation = spawn.transform.rotation;
        }

        if (cc != null) cc.enabled = true;
    }

    private static PlayerSpawnPoint FindSpawn(string id)
    {
        var spawns = Object.FindObjectsOfType<PlayerSpawnPoint>(true);
        if (spawns.Length == 0)
            return null;

        if (string.IsNullOrEmpty(id))
            return spawns[0];

        for (int i = 0; i < spawns.Length; i++)
        {
            if (spawns[i] != null && spawns[i].SpawnId == id)
                return spawns[i];
        }

        return spawns[0];
    }
}
