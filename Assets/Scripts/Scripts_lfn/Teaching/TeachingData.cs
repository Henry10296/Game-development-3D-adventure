using UnityEngine;
using UnityEngine.Video;

[System.Serializable]
public class TeachingData
{
    public string title;
    [TextArea(3, 10)]
    public string content;
    public VideoClip video;
}