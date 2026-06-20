using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private float masterVolume = 1f;
    [SerializeField] private float musicVolume = 0.35f;
    [SerializeField] private float sfxVolume = 0.85f;
    [SerializeField] private float engineVolume = 0.45f;
    [SerializeField] private float minEnginePitch = 0.7f;
    [SerializeField] private float maxEnginePitch = 1.6f;

    private AudioSource musicSource;
    private AudioSource engineSource;
    private AudioSource sfxSource;

    private AudioClip engineClip;
    private AudioClip crashClip;
    private AudioClip coinClip;
    private AudioClip buttonClip;
    private AudioClip borderClip;
    private AudioClip musicClip;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void CreateManager()
    {
        if (Instance != null)
        {
            return;
        }

        GameObject audioObject = new GameObject("AudioManager");
        audioObject.AddComponent<AudioManager>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        engineSource = gameObject.AddComponent<AudioSource>();
        sfxSource = gameObject.AddComponent<AudioSource>();

        musicSource.loop = true;
        musicSource.playOnAwake = false;
        engineSource.loop = true;
        engineSource.playOnAwake = false;
        sfxSource.playOnAwake = false;

        musicSource.spatialBlend = 0f;
        engineSource.spatialBlend = 0f;
        sfxSource.spatialBlend = 0f;

        LoadClips();
    }

    void Start()
    {
        HandleSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    void LoadClips()
    {
        engineClip = Resources.Load<AudioClip>("Audio/engine");
        crashClip = Resources.Load<AudioClip>("Audio/crash");
        coinClip = Resources.Load<AudioClip>("Audio/coin");
        buttonClip = Resources.Load<AudioClip>("Audio/button");
        borderClip = Resources.Load<AudioClip>("Audio/border");
        musicClip = Resources.Load<AudioClip>("Audio/music");
    }

    void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StopEngine();

        if (IsGameplayScene(scene.name))
        {
            PlayMusic();
            return;
        }

        if (scene.name == "MainManu" || scene.name == "Garage")
        {
            PlayMusic();
            return;
        }

        StopMusic();
    }

    static bool IsGameplayScene(string sceneName)
    {
        return sceneName == "Level01" || sceneName == "SampleScene";
    }

    public void PlayMusic()
    {
        if (musicClip == null || musicSource == null)
        {
            return;
        }

        if (musicSource.clip != musicClip)
        {
            musicSource.clip = musicClip;
        }

        musicSource.volume = masterVolume * musicVolume;
        if (!musicSource.isPlaying)
        {
            musicSource.Play();
        }
    }

    public void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }

    public void UpdateEngine(float speedMph)
    {
        if (engineClip == null || engineSource == null)
        {
            return;
        }

        if (engineSource.clip != engineClip)
        {
            engineSource.clip = engineClip;
        }

        if (speedMph < 2f)
        {
            if (engineSource.isPlaying)
            {
                engineSource.Stop();
            }
            return;
        }

        float speedRatio = Mathf.Clamp01(speedMph / 120f);
        engineSource.pitch = Mathf.Lerp(minEnginePitch, maxEnginePitch, speedRatio);
        engineSource.volume = masterVolume * engineVolume * Mathf.Lerp(0.35f, 1f, speedRatio);

        if (!engineSource.isPlaying)
        {
            engineSource.Play();
        }
    }

    public void StopEngine()
    {
        if (engineSource != null)
        {
            engineSource.Stop();
        }
    }

    public void PlayCrash()
    {
        PlaySfx(crashClip, 1f);
        StopEngine();
    }

    public void PlayCoin()
    {
        PlaySfx(coinClip, 0.9f);
    }

    public void PlayMagnetPickup()
    {
        if (coinClip == null || sfxSource == null)
        {
            return;
        }

        float previousPitch = sfxSource.pitch;
        sfxSource.pitch = 1.28f;
        PlaySfx(coinClip, 1f);
        sfxSource.pitch = previousPitch;
    }

    public void PlayLifePickup()
    {
        if (coinClip == null || sfxSource == null)
        {
            return;
        }

        float previousPitch = sfxSource.pitch;
        sfxSource.pitch = 1.45f;
        PlaySfx(coinClip, 1f);
        sfxSource.pitch = previousPitch;
    }

    public void PlayButtonClick()
    {
        PlaySfx(buttonClip, 0.75f);
    }

    public void PlayBorderHit()
    {
        PlaySfx(borderClip, 0.95f);
    }

    void PlaySfx(AudioClip clip, float volumeScale)
    {
        if (clip == null || sfxSource == null)
        {
            return;
        }

        sfxSource.PlayOneShot(clip, masterVolume * sfxVolume * volumeScale);
    }
}
