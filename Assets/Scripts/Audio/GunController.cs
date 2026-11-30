using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class GunController : MonoBehaviour
{
    public AudioSource sfxSource;
    public AudioClip[] shootClips;

    [Range(0f, 1f)]
    public float volume = 0.6f;

    [Tooltip("Khoảng cách tối thiểu (giây) giữa 2 lần phát tiếng để tránh chồng tiếng khi bắn nhanh")]
    public float minSoundInterval = 0.05f;

    private float lastSoundTime = -999f;

    private void Awake()
    {
        if (sfxSource == null)
        {
            sfxSource = GetComponent<AudioSource>();
        }

        if (sfxSource != null)
        {
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;
        }
    }

    public void Shoot()
    {
        if (sfxSource == null || shootClips == null || shootClips.Length == 0) return;
        if (Time.time < lastSoundTime + minSoundInterval) return;

        AudioClip clip = shootClips[Random.Range(0, shootClips.Length)];
        if (clip == null) return;

        lastSoundTime = Time.time;
        sfxSource.pitch = Random.Range(0.92f, 1.08f);
        sfxSource.PlayOneShot(clip, volume);
    }
}
