using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip bgmClip;
    [SerializeField] private AudioClip buttonClickClip;
    [SerializeField] private AudioClip plantingClip;
    [SerializeField] private AudioClip choppingClip;

    [Header("Volumes")]
    [Range(0f, 1f)] [SerializeField] private float bgmVolume = 0.40f;
    [Range(0f, 1f)] [SerializeField] private float sfxVolume = 0.85f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (bgmSource == null)
        {
            bgmSource = gameObject.AddComponent<AudioSource>();
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
        }

        ConfigureSources();
    }

    private void Start()
    {
        PlayBGM();
    }

    private void ConfigureSources()
    {
        if (bgmSource != null)
        {
            bgmSource.loop = true;
            bgmSource.playOnAwake = false;
            bgmSource.volume = bgmVolume;
            if (bgmClip != null)
            {
                bgmSource.clip = bgmClip;
            }
        }

        if (sfxSource != null)
        {
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.volume = sfxVolume;
        }
    }

    public void PlayBGM()
    {
        if (bgmSource != null && bgmClip != null)
        {
            if (bgmSource.clip != bgmClip)
            {
                bgmSource.clip = bgmClip;
            }
            if (!bgmSource.isPlaying)
            {
                bgmSource.volume = bgmVolume;
                bgmSource.Play();
            }
        }
    }

    public void StopBGM()
    {
        if (bgmSource != null && bgmSource.isPlaying)
        {
            bgmSource.Stop();
        }
    }

    public void PlayButtonClick()
    {
        if (sfxSource != null && buttonClickClip != null)
        {
            sfxSource.PlayOneShot(buttonClickClip, sfxVolume);
        }
    }

    public void PlayPlanting()
    {
        if (sfxSource != null && plantingClip != null)
        {
            sfxSource.PlayOneShot(plantingClip, sfxVolume * 0.95f);
        }
    }

    public void PlayChopping()
    {
        if (sfxSource != null && choppingClip != null)
        {
            sfxSource.PlayOneShot(choppingClip, sfxVolume);
        }
    }

    public void SetClips(AudioClip bgm, AudioClip click, AudioClip plant, AudioClip chop)
    {
        bgmClip = bgm;
        buttonClickClip = click;
        plantingClip = plant;
        choppingClip = chop;
        ConfigureSources();
    }
}
