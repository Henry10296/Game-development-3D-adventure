using UnityEngine;
 
[CreateAssetMenu(menuName = "Parkour Menu/Create New Parkour Action")]
 
public class NewParkourSystem : ScriptableObject
{
    [Header("Checking Obstacle Height")]
    public string animationName;
    [SerializeField] string barrierTag;
    [SerializeField] float minimumHeight;
    [SerializeField] float maximumHeight;
 
    [Header("Rotating Player toward Barrier")]
    public bool lookAtBarrier;
    public Quaternion RequiredRotation { get; set; }
 
    [Header("Target Matching")]
    public bool AllowTargetMatching = true;
    public AvatarTarget compareBodyPart;
    public float startTime;
    public float endTime;
    public Vector3 ComparePosition {  get; set; }
    public float parkourActionDelay;
    
    public Vector3 PositionAXIS;
 
    public bool CheckBarrierHeight(BarrierChecker.BarrierInfo hitData, Transform player)
    {
        //CHeck Barrier Tag
        if(!string.IsNullOrEmpty(barrierTag) && hitData.hitInfo.transform.tag != barrierTag)
        {  
            return false; 
        }
 
        float checkHeightBarrier = hitData.heightInfo.point.y - player.position.y;
        // Debug.Log("Barrier Height = " + checkHeightBarrier);
        if(checkHeightBarrier < minimumHeight || checkHeightBarrier > maximumHeight)
        {
            return false;
        }
        else
        {
            if(lookAtBarrier)
            {
                //Debug.Log("Looking at the barrier");
                RequiredRotation = Quaternion.LookRotation(-hitData.hitInfo.normal);
            }
            if(AllowTargetMatching)
            {
                ComparePosition = hitData.heightInfo.point;
            }
            return true;
        }
 
    }
}