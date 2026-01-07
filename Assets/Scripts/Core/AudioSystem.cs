using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// 音效配置 ScriptableObject
/// </summary>
[CreateAssetMenu(fileName = "AudioConfig", menuName = "Performance/Audio Config")]
public class AudioConfig : ScriptableObject
{
    public AudioClip clip;
    public AudioMixerGroup mixerGroup;
    [Range(0f, 1f)] public float volume = 1f;
    [Range(0f, 3f)] public float pitch = 1f;
    public bool loop;
    public float fadeInDuration = 0f;
    public float fadeOutDuration = 0f;
}

/// <summary>
/// 音效类型枚举·
/// </summary>
public enum AudioType
{
    SFX,        // 音效
    BGM,        // 背景音乐
    Voice,      // 语音
    Ambient     // 环境音
}
public class AudioSystem : MonoBehaviour
{
    private static AudioSystem _instance;
    public static AudioSystem Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<AudioSystem>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("AudioManager");
                    _instance = go.AddComponent<AudioSystem>();
                }
            }
            return _instance;
        }
    }

    [Header("Audio Source Pools")]
    [SerializeField] private int sfxPoolSize = 10;
    [SerializeField] private int voicePoolSize = 3;
    
    private Dictionary<AudioType, Queue<AudioSource>> _audioPools;
    private Dictionary<string, AudioSource> _activeSources; // 用于追踪特定音频
    private AudioSource _bgmSource;
    private Coroutine _bgmFadeCoroutine;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
        
        InitializeAudioPools();
    }

    private void InitializeAudioPools()
    {
        _audioPools = new Dictionary<AudioType, Queue<AudioSource>>();
        _activeSources = new Dictionary<string, AudioSource>();
        
        // 创建 SFX 对象池
        _audioPools[AudioType.SFX] = new Queue<AudioSource>();
        for (int i = 0; i < sfxPoolSize; i++)
        {
            _audioPools[AudioType.SFX].Enqueue(CreateAudioSource($"SFX_{i}"));
        }
        
        // 创建 Voice 对象池
        _audioPools[AudioType.Voice] = new Queue<AudioSource>();
        for (int i = 0; i < voicePoolSize; i++)
        {
            _audioPools[AudioType.Voice].Enqueue(CreateAudioSource($"Voice_{i}"));
        }
        
        // BGM 专用 AudioSource
        _bgmSource = CreateAudioSource("BGM");
    }

    private AudioSource CreateAudioSource(string name)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(transform);
        AudioSource source = go.AddComponent<AudioSource>();
        source.playOnAwake = false;
        return source;
    }

    /// <summary>
    /// 播放音效 (简单版本)
    /// </summary>
    public AudioSource PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return null;
        
        AudioSource source = GetAvailableSource(AudioType.SFX);
        if (source != null)
        {
            source.clip = clip;
            source.volume = volume;
            source.loop = false;
            source.Play();
        }
        return source;
    }

    /// <summary>
    /// 播放音效 (配置版本)
    /// </summary>
    public AudioSource PlaySFX(AudioConfig config, Vector3? position = null)
    {
        if (config == null || config.clip == null) return null;
        
        AudioSource source = GetAvailableSource(AudioType.SFX);
        if (source != null)
        {
            ApplyAudioConfig(source, config);
            
            // 3D 音效位置
            if (position.HasValue)
            {
                source.spatialBlend = 1f; // 3D
                source.transform.position = position.Value;
            }
            else
            {
                source.spatialBlend = 0f; // 2D
            }
            
            source.Play();
            
            if (config.fadeInDuration > 0)
            {
                StartCoroutine(FadeIn(source, config.fadeInDuration, config.volume));
            }
        }
        return source;
    }

    /// <summary>
    /// 播放背景音乐
    /// </summary>
    public void PlayBGM(AudioConfig config, bool crossfade = true)
    {
        if (config == null || config.clip == null) return;

        if (_bgmFadeCoroutine != null)
        {
            StopCoroutine(_bgmFadeCoroutine);
        }

        if (crossfade && _bgmSource.isPlaying)
        {
            _bgmFadeCoroutine = StartCoroutine(CrossfadeBGM(config));
        }
        else
        {
            ApplyAudioConfig(_bgmSource, config);
            _bgmSource.Play();
            
            if (config.fadeInDuration > 0)
            {
                _bgmFadeCoroutine = StartCoroutine(FadeIn(_bgmSource, config.fadeInDuration, config.volume));
            }
        }
    }

    /// <summary>
    /// 停止背景音乐
    /// </summary>
    public void StopBGM(float fadeOutDuration = 0f)
    {
        if (_bgmFadeCoroutine != null)
        {
            StopCoroutine(_bgmFadeCoroutine);
        }

        if (fadeOutDuration > 0)
        {
            _bgmFadeCoroutine = StartCoroutine(FadeOut(_bgmSource, fadeOutDuration));
        }
        else
        {
            _bgmSource.Stop();
        }
    }

    /// <summary>
    /// 播放语音 (带标识符，可控制)
    /// </summary>
    public AudioSource PlayVoice(string id, AudioConfig config)
    {
        // 停止之前的同 ID 语音
        if (_activeSources.ContainsKey(id))
        {
            _activeSources[id].Stop();
            _activeSources.Remove(id);
        }

        AudioSource source = GetAvailableSource(AudioType.Voice);
        if (source != null)
        {
            ApplyAudioConfig(source, config);
            source.Play();
            _activeSources[id] = source;
            
            StartCoroutine(RemoveSourceWhenFinished(id, source));
        }
        return source;
    }

    /// <summary>
    /// 停止特定语音
    /// </summary>
    public void StopVoice(string id, float fadeOutDuration = 0f)
    {
        if (_activeSources.ContainsKey(id))
        {
            AudioSource source = _activeSources[id];
            if (fadeOutDuration > 0)
            {
                StartCoroutine(FadeOut(source, fadeOutDuration));
            }
            else
            {
                source.Stop();
            }
            _activeSources.Remove(id);
        }
    }

    private AudioSource GetAvailableSource(AudioType type)
    {
        if (!_audioPools.ContainsKey(type))
            return null;

        Queue<AudioSource> pool = _audioPools[type];
        
        // 寻找未使用的 AudioSource
        AudioSource source = pool.FirstOrDefault(s => !s.isPlaying);
        
        if (source == null && pool.Count > 0)
        {
            // 所有都在使用，复用最早的
            source = pool.Dequeue();
            pool.Enqueue(source);
        }
        
        return source;
    }

    private void ApplyAudioConfig(AudioSource source, AudioConfig config)
    {
        source.clip = config.clip;
        source.volume = config.volume;
        source.pitch = config.pitch;
        source.loop = config.loop;
        source.outputAudioMixerGroup = config.mixerGroup;
    }

    private System.Collections.IEnumerator FadeIn(AudioSource source, float duration, float targetVolume)
    {
        source.volume = 0f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            source.volume = Mathf.Lerp(0f, targetVolume, elapsed / duration);
            yield return null;
        }
        
        source.volume = targetVolume;
    }

    private System.Collections.IEnumerator FadeOut(AudioSource source, float duration)
    {
        float startVolume = source.volume;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            source.volume = Mathf.Lerp(startVolume, 0f, elapsed / duration);
            yield return null;
        }
        
        source.Stop();
        source.volume = startVolume;
    }

    private System.Collections.IEnumerator CrossfadeBGM(AudioConfig newConfig)
    {
        float fadeDuration = Mathf.Max(newConfig.fadeInDuration, 0.5f);
        AudioSource oldSource = _bgmSource;
        AudioSource newSource = CreateAudioSource("BGM_Temp");
        
        ApplyAudioConfig(newSource, newConfig);
        newSource.volume = 0f;
        newSource.Play();
        
        float elapsed = 0f;
        float oldVolume = oldSource.volume;
        
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            
            oldSource.volume = Mathf.Lerp(oldVolume, 0f, t);
            newSource.volume = Mathf.Lerp(0f, newConfig.volume, t);
            
            yield return null;
        }
        
        oldSource.Stop();
        Destroy(oldSource.gameObject);
        _bgmSource = newSource;
        _bgmSource.name = "BGM";
    }

    private System.Collections.IEnumerator RemoveSourceWhenFinished(string id, AudioSource source)
    {
        yield return new WaitWhile(() => source.isPlaying);
        
        if (_activeSources.ContainsKey(id) && _activeSources[id] == source)
        {
            _activeSources.Remove(id);
        }
    }
}
