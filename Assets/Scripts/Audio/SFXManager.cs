using UnityEngine;

/// <summary>
/// Global singleton for playing one-shot sound effects.
/// Attach to a persistent GameObject in the scene (e.g., "AudioManagers").
/// </summary>
public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance { get; private set; }

    [Header("Pool Size")]
    [SerializeField] private int _sourcePoolSize = 8;

    private AudioSource[] _pool;
    private int _nextIndex;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        //Build a pool of AudioSources so multiple SFX can overlap
        _pool = new AudioSource[_sourcePoolSize];
        for(int i = 0; i < _sourcePoolSize; i++)
        {
            _pool[i] = gameObject.AddComponent<AudioSource>();
            _pool[i].playOnAwake = false;
        }
    }

    /// <summary>
    /// Play a clip at default volume.
    /// </summary>
    public void PlaySFX(AudioClip clip)
    {
        PlaySFX(clip, 1f);
    }

    /// <summary>
    /// Play a clip at a specific volume (0-1).
    /// </summary>
    public void PlaySFX(AudioClip clip, float volume)
    {
        if(clip == null) return;

        AudioSource source = _pool[_nextIndex];
        source.clip = clip;
        source.volume = volume;
        source.Play();

        _nextIndex = (_nextIndex + 1) % _pool.Length;
    }

    /// <summary>
    /// Play a clip with a random pitch variation for variety (e.g., footsteps).
    /// </summary>
    public void PlaySFXRandomPitch(AudioClip clip, float volume = 1f, float minPitch = 0.9f, float maxPitch = 1.1f)
    {
        if(clip == null) return;

        AudioSource source = _pool[_nextIndex];
        source.clip = clip;
        source.volume = volume;
        source.pitch = Random.Range(minPitch, maxPitch);
        source.Play();

        _nextIndex = (_nextIndex + 1) % _pool.Length;
    }
}
