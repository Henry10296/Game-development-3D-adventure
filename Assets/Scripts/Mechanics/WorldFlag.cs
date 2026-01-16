using UnityEngine;

public class WorldFlag : MonoBehaviour
{
    public string id;
    public bool value;

    public void Apply(bool newValue)
    {
        value = newValue;
    }
}
