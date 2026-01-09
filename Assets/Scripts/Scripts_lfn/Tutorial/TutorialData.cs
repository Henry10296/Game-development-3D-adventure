using UnityEngine;

[CreateAssetMenu(fileName = "NewTutorialData", menuName = "山海经/教学文字数据")]
public class TutorialData : ScriptableObject
{
    public string title;            // 教学标题
    [TextArea(3, 10)]
    public string content;          // 教学内容描述
}