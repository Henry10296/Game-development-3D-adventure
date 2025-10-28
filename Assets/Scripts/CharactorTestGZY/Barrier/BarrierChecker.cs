using JetBrains.Annotations;
using UnityEngine;

public class BarrierChecker : MonoBehaviour
{
    public Vector3 rayOffset = new Vector3(0, 0.2f, 0);
    public float rayLength = 0.9f;
    public LayerMask BarrierLayer;


    public BarrierInfo CheckBarrier()
    {
        var hitData = new BarrierInfo();
        Vector3 rayOrigin = transform.position + rayOffset;
        bool hitFound = Physics.Raycast(rayOrigin, transform.forward, out RaycastHit hitInfo, rayLength, BarrierLayer);

        Debug.DrawRay(rayOrigin, transform.forward * rayLength, (hitData.hitFound) ? Color.red : Color.green);

        return hitData;
    }
       public struct BarrierInfo
    {
        public bool hitFound;
        public RaycastHit hitInfo;
    }
    
}
