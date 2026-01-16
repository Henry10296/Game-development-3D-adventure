using UnityEngine;

public class TestManager : MonoBehaviour
{


    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            PlayerManager.Instance.Damage(5000);
        }
    }
}
