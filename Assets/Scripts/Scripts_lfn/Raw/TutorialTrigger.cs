/*using UnityEngine;
using UnityEngine.Video;

public class TutorialTrigger : MonoBehaviour
{
    public TutorialData tutorialData;    // 对应的文字数据
    public VideoPlayer sceneVideoPlayer; // 场景里那个负责播视频的物体

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // 把文字和对应的视频播放器一起传给管理器
            TutorialManager.Instance.ShowTutorial(tutorialData, sceneVideoPlayer);
            gameObject.SetActive(false); // 触发后禁用
        }
    }
}*/