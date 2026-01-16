using UnityEngine;
using UnityEngine.SceneManagement;

public class Bootstrapper : MonoBehaviour
{
    [Header("Global Roots")]
    [SerializeField] private GameObject[] globalRoots;

    private static bool _bootstrapped;

    private void Awake()
    {
        if (_bootstrapped)
        {
            Destroy(gameObject);
            return;
        }

        _bootstrapped = true;
        DontDestroyOnLoad(gameObject);

        for (int i = 0; i < globalRoots.Length; i++)
        {
            var go = globalRoots[i];
            if (go == null) continue;
            DontDestroyOnLoad(go);
        }
    }
}
