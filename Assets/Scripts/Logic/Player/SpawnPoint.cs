using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private string spawnId = "Default";

    public string SpawnId => spawnId;

    public static SpawnPoint Find(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;
        SpawnPoint[] points = Object.FindObjectsOfType<SpawnPoint>();
        for (int i = 0; i < points.Length; i++)
        {
            if (points[i] != null && points[i].SpawnId == id)
                return points[i];
        }
        return null;
    }
}
