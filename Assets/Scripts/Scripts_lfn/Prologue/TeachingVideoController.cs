using UnityEngine;
using UnityEngine.Video;

public class TeachingVideoController : MonoBehaviour
{
    public static TeachingVideoController Instance;

    public VideoPlayer videoPlayer;

    private void Awake()
    {
        Instance = this;
        videoPlayer.Stop();
    }

    public void Play(VideoClip clip)
    {
        videoPlayer.Stop();
        videoPlayer.clip = clip;
        videoPlayer.prepareCompleted += OnPrepared;
        videoPlayer.Prepare();
    }

    private void OnPrepared(VideoPlayer vp)
    {
        vp.prepareCompleted -= OnPrepared;
        vp.Play();
    }

    public void Stop()
    {
        videoPlayer.Stop();
    }
}