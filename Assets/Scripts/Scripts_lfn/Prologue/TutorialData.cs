using UnityEngine;
using UnityEngine.Video;

[CreateAssetMenu(fileName = "NewTutorialData", menuName = "山海经/教学数据")]
public class TutorialData : ScriptableObject
{
    public string title;

    [TextArea(3, 10)]
    public string content;

    public VideoClip videoClip;   // 👈 新增：教学视频
}