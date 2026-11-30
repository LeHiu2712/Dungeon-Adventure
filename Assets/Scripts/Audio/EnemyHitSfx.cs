using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class EnemyHitSfx : MonoBehaviour
{
    public static EnemyHitSfx Instance { get; private set; }

    [Header("Enemy Hit Audio")]
    public AudioSource sfxSource;
    public AudioClip[] hitClips;

    [Range(0f, 1f)]
    public float volume = 1f;

    [Range(0.7f, 1.3f)]
    public float minPitch = 0.92f;
    [Range(0.7f, 1.3f)]
    public float maxPitch = 1.08f;

    [Tooltip("Khoảng cách tối thiểu (giây) giữa 2 lần phát tiếng trúng đạn trên toàn màn hình")]
    public float minSoundInterval = 0.05f;

    [Header("Player Hit Audio")]
    public AudioClip[] playerHitClips;
    [Range(0f, 1f)]
    public float playerHitVolume = 0.9f;
    [Tooltip("Khoảng cách tối thiểu (giây) giữa 2 lần phát tiếng Player bị đánh")]
    public float minPlayerHitInterval = 0.15f;

    private float lastPlayerHitTime = -999f;

    [Header("Game Result Audio")]
    public AudioClip gameOverClip;
    public bool loopGameOverClip = false;

    public AudioClip victoryClip;
    public bool loopVictoryClip = true;

    [Range(0f, 1f)]
    public float resultVolume = 0.8f;
    [Tooltip("Tự động dừng nhạc nền khi phát tiếng GameOver / Victory để âm thanh rõ hơn")]
    public bool stopBgmOnResult = true;

    private float lastSoundTime = -999f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;

        if (sfxSource == null)
        {
            sfxSource = GetComponent<AudioSource>();
        }

        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;
    }

    public void PlayHitSound()
    {
        if (sfxSource == null || hitClips == null || hitClips.Length == 0) return;
        if (Time.time - lastSoundTime < minSoundInterval) return;

        int index = Random.Range(0, hitClips.Length);
        AudioClip clip = hitClips[index];

        if (clip != null)
        {
            lastSoundTime = Time.time;

            float low = Mathf.Min(minPitch, maxPitch);
            float high = Mathf.Max(minPitch, maxPitch);
            sfxSource.pitch = Random.Range(low, high);

            sfxSource.PlayOneShot(clip, volume);
        }
    }

    public void PlayPlayerHitSound()
    {
        if (sfxSource == null || playerHitClips == null || playerHitClips.Length == 0) return;
        if (Time.time - lastPlayerHitTime < minPlayerHitInterval) return;

        AudioClip clip = playerHitClips[Random.Range(0, playerHitClips.Length)];
        if (clip != null)
        {
            lastPlayerHitTime = Time.time;
            sfxSource.pitch = Random.Range(0.95f, 1.05f);
            sfxSource.PlayOneShot(clip, playerHitVolume);
        }
    }

    public void PlayGameOverSound()
    {
        PlayResultClip(gameOverClip, loopGameOverClip);
    }

    public void PlayVictorySound()
    {
        PlayResultClip(victoryClip, loopVictoryClip);
    }

    public void StopResultSound()
    {
        if (sfxSource == null) return;
        sfxSource.loop = false;
        sfxSource.Stop();
    }

    private void PlayResultClip(AudioClip clip, bool shouldLoop)
    {
        if (stopBgmOnResult && BackgroundMusic.Instance != null)
        {
            BackgroundMusic.Instance.StopMusic();
        }

        if (sfxSource == null || clip == null) return;

        // Trả pitch về chuẩn 1.0 để nhạc không bị méo cao độ do tiếng trúng đạn trước đó
        sfxSource.pitch = 1f;

        if (shouldLoop)
        {
            sfxSource.Stop();
            sfxSource.clip = clip;
            sfxSource.volume = resultVolume;
            sfxSource.loop = true;
            sfxSource.Play();
        }
        else
        {
            sfxSource.loop = false;
            sfxSource.PlayOneShot(clip, resultVolume);
        }
    }
}
