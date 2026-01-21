using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using SCPE;

[RequireComponent(typeof(PlayableDirector))]
public class TimelineAutoBlackBars : MonoBehaviour
{
    [Header("设置")]
    public Volume globalVolume;
    public float targetSize = 0.3f;
    public float fadeInDuration = 1.0f;
    public float fadeOutDuration = 1.0f;

    private PlayableDirector _director;
    private BlackBars _blackBars;

    // 【关键修复】增加一个标记，记录“我刚刚是不是在播放”
    private bool _wasPlaying = false;

    void Start()
    {
        _director = GetComponent<PlayableDirector>();
        if (globalVolume == null) globalVolume = FindObjectOfType<Volume>();

        if (globalVolume != null)
        {
            if (globalVolume.profile.TryGet<BlackBars>(out _blackBars))
            {
                // 注意：Start里不要强制设为0了，因为可能另一个Timeline正在播
                _blackBars.size.overrideState = true;
            }
        }
    }

    void Update()
    {
        if (_blackBars == null || _director == null) return;

        // 情况 1：正在播放
        if (_director.state == PlayState.Playing)
        {
            _wasPlaying = true; // 标记：我正在干活

            double currentTime = _director.time;
            double remainingTime = _director.duration - currentTime;

            // 强制开启 Override，防止被别人关了
            _blackBars.size.overrideState = true;

            // 计算逻辑不变
            if (remainingTime <= fadeOutDuration)
            {
                float fadeRatio = (float)(remainingTime / fadeOutDuration);
                _blackBars.size.value = Mathf.Lerp(0f, targetSize, fadeRatio);
            }
            else if (currentTime <= fadeInDuration)
            {
                float fadeRatio = (float)(currentTime / fadeInDuration);
                _blackBars.size.value = Mathf.Lerp(0f, targetSize, fadeRatio);
            }
            else
            {
                _blackBars.size.value = targetSize;
            }
        }
        // 情况 2：没在播放（可能是刚停，也可能是停了很久）
        else
        {
            // 【核心修复逻辑】
            // 只有当我“刚刚还在播放”的时候，我才负责把黑边归零。
            // 归零一次之后，我就把 _wasPlaying 设为 false。
            // 下一帧开始，我就不再碰 globalVolume 了，把控制权交给别的 Timeline！
            if (_wasPlaying)
            {
                _blackBars.size.value = 0f;
                _wasPlaying = false; // 任务完成，闭嘴挂机
            }
        }
    }

    // 只有脚本被销毁或禁用时，才强制清理（作为保险）
    private void OnDisable()
    {
        // 只有当我正在控制时被打断，我才负责清理
        if (_wasPlaying && _blackBars != null)
        {
            _blackBars.size.value = 0f;
            _wasPlaying = false;
        }
    }
}