using UnityEngine;

/// <summary>
/// Singleton that handles looping background music.
/// Attach to the same "AudioManagers" GameObject as SFXManager.
/// Assign a default track in the Inspector, or call PlayTrack() from a level script.
/// </summary>
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [Header("Music Settings")]
    [SerializeField] private AudioClip _defaultTrack;
    [SerializeField] [Range(0f, 1f)] private float _musicVolume = 0.5f;
    [SerializeField] private float _fadeDuration = 1f;

    private AudioSource _sourceA;
    private AudioSource _sourceB;
    private AudioSource _activeSource;
    private bool _isFading;
    private float _fadeTimer;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        _sourceA = gameObject.AddComponent<AudioSource>();
        _sourceB = gameObject.AddComponent<AudioSource>();

        ConfigureSource(_sourceA);
        ConfigureSource(_sourceB);

        _activeSource = _sourceA;
    }

    private void Start()
    {
        if(_defaultTrack != null)
        {
            PlayTrack(_defaultTrack);
        }
    }

    private void Update()
    {
        if(!_isFading) return;

        _fadeTimer += Time.deltaTime;
        float t = Mathf.Clamp01(_fadeTimer / _fadeDuration);

        AudioSource oldSource = (_activeSource == _sourceA) ? _sourceB : _sourceA;
        _activeSource.volume = Mathf.Lerp(0f, _musicVolume, t);
        oldSource.volume = Mathf.Lerp(_musicVolume, 0f, t);

        if(t >= 1f)
        {
            _isFading = false;
            oldSource.Stop();
        }
    }

    /// <summary>
    /// Crossfade to a new music track. If the same track is already playing, does nothing.
    /// </summary>
    public void PlayTrack(AudioClip track)
    {
        if(track == null) return;
        if(_activeSource.clip == track && _activeSource.isPlaying) return;

        //Swap active source
        AudioSource newSource = (_activeSource == _sourceA) ? _sourceB : _sourceA;
        newSource.clip = track;
        newSource.volume = 0f;
        newSource.Play();

        _activeSource = newSource;
        _fadeTimer = 0f;
        _isFading = true;
    }

    /// <summary>
    /// Stop music with a fade-out.
    /// </summary>
    public void StopMusic()
    {
        if(_activeSource.isPlaying)
        {
            //Fade out by swapping to a silent source
            AudioSource newSource = (_activeSource == _sourceA) ? _sourceB : _sourceA;
            newSource.clip = null;
            newSource.volume = 0f;

            _activeSource = newSource;
            _fadeTimer = 0f;
            _isFading = true;
        }
    }

    public void SetVolume(float volume)
    {
        _musicVolume = Mathf.Clamp01(volume);
        if(!_isFading)
        {
            _activeSource.volume = _musicVolume;
        }
    }

    private void ConfigureSource(AudioSource source)
    {
        source.playOnAwake = false;
        source.loop = true;
        source.volume = 0f;
    }
}
