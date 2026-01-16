using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "SceneSequence", menuName = "Game/Scene Sequence")]
public class SceneSequence : ScriptableObject
{
    [SerializeField] private List<string> sceneNames = new List<string>();

    public string GetNextSceneName()
    {
        if (sceneNames == null || sceneNames.Count == 0)
            return null;

        string current = SceneManager.GetActiveScene().name;
        int index = sceneNames.IndexOf(current);
        if (index < 0)
            return sceneNames[0];
        int nextIndex = index + 1;
        if (nextIndex >= sceneNames.Count)
            return null;
        return sceneNames[nextIndex];
    }
}
