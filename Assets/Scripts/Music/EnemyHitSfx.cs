using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class EnemyHitSfx : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioSource sfxSource;
    public AudioClip[] hitClips;

    [Range(0f, 1f)]
    public float volume = 1f;

    [Range(0.7f, 1.3f)]
    public float minPitch = 0.92f;
    [Range(0.7f, 1.3f)]
    public float maxPitch = 1.08f;

    [Tooltip("Khoảng cách tối thiểu (giây) giữa 2 lần phát tiếng trúng đạn")]
    public float minSoundInterval = 0.05f;

    private float lastSoundTime;

    private void Awake()
    {
        if (sfxSource == null)
        {
            sfxSource = GetComponent<AudioSource>();
        }

        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f; // Đảm bảo âm thanh 2D rõ ràng, không bị suy giảm theo trục Z
    }

    public void PlayHitSound()
    {
        if (sfxSource == null || hitClips == null || hitClips.Length == 0)
        {
            return;
        }

        // Chống spam tiếng khi nhiều viên đạn trúng cùng lúc
        if (Time.time - lastSoundTime < minSoundInterval)
        {
            return;
        }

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
}