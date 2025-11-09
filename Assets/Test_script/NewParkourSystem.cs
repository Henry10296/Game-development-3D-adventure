using UnityEditor;
using UnityEngine;
[CreateAssetMenu(menuName = "Parkour Menu/Create New Parkour Action")]
public class NewParkourSystem : ScriptableObject
{

    [Header("Checking Obstacle Height")]
    public string animationName;
    [SerializeField] float minimumHeight;
    [SerializeField] float maximumHeight;
    
    [Header("Rotating Player toward Barrier")]
    public bool LookAtBarrier;
    
    public Quaternion RequiredRotation {get; set; }
    
    [Header("Target Matching")]
    public bool AllowTargetMatching = true;

    public AvatarTarget compareBodyPart;
    public float startTime;
    public float endTime;
    
    public Vector3 ComparePosition {get; set;}
    public Vector3 PositionAXIS;

    public bool CheckBarrierHeight(BarrierChecker.BarrierInfo hitInfo, Transform player)
    {
        float checkHeight = hitInfo.heightInfo.point.y - player.position.y;
        //Debug.Log("Height of barrier = "+ checkHeight);
        if (checkHeight < minimumHeight || checkHeight > maximumHeight)
        {
            return false;
        }
        else
        {
            if (LookAtBarrier)
            {
                Debug.Log("Look at barrier");
                RequiredRotation = Quaternion.LookRotation(-hitInfo.hitInfo.normal);
            }

            if (AllowTargetMatching)
            {
                ComparePosition = hitInfo.heightInfo.point;
            }
            return true;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
