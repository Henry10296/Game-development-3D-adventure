using UnityEngine;
using UnityEngine.Playables; // 必须引入这个命名空间

public class TimelineTrigger : MonoBehaviour
{
    [Header("设置")]
    [Tooltip("把挂着 PlayableDirector 的物体拖进来，或者直接用自己的")]
    public PlayableDirector director;

    [Tooltip("是否只播放一次？")]
    public bool playOnce = true;

    private bool hasPlayed = false;

    private void Start()
    {
        // 如果没有手动赋值，就尝试获取自己身上的组件
        if (director == null)
        {
            director = GetComponent<PlayableDirector>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // 1. 只有玩家才能触发
        if (other.CompareTag("Player"))
        {
            // 2. 如果已经播过且设置了只播一次，就跳过
            if (playOnce && hasPlayed) return;

            // 3. 播放 Timeline
            if (director != null)
            {
                director.Play();
                hasPlayed = true;

                // 可选：在这里你可以禁用玩家的移动控制，防止他在播片时乱跑
                // DisablePlayerControl(); 
            }
        }
    }
}