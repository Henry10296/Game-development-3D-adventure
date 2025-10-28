using UnityEngine;

public class ParkourController : MonoBehaviour
{
    public BarrierChecker barrierChecker;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       var hitData =  barrierChecker.CheckBarrier();

       if (hitData.hitFound)
       {
           Debug.Log("Object Found"+hitData.hitInfo.transform.name);
       }
    }
    
}
