using UnityEngine;

public class BarrierController : MonoBehaviour
{
    public BarrierChecker barrierChecker;

  
    // Update is called once per frame
    void Update()
    {
        var hitDaata= barrierChecker.CheckBarrier();
        if (hitDaata.hitFound)
        {
            Debug.Log("Barrier Found"+hitDaata.hitInfo.transform.name);
        }
    }
}
