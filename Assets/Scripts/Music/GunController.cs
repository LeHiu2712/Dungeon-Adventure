using UnityEngine;

public class GunController : MonoBehaviour
{
    public AudioSource sfxSource;
    public AudioClip[] shootClips;
    [Tooltip("Khoảng cách tối thiểu (giây) giữa 2 lần phát tiếng để tránh chồng tiếng khi bắn nhanh")]
    [Tooltip("Khoảng cách tối thiểu (giây) giữa 2 lần phát tiếng để tránh chồng tiếng khi bắn nhanh")]      
    public float minSoundInterval = 0.05f;

    private float lastSoundTime;

    public void Shoot()
    {
        // Logic sinh đạn của bạn ở đây...

        if (sfxSource == null || shootClips == null || shootClips.Length == 0) return;
        if (Time.time < lastSoundTime + minSoundInterval) return;

        lastSoundTime = Time.time;
        sfxSource.pitch = Random.Range(0.92f, 1.08f);
        AudioClip clip = shootClips[Random.Range(0, shootClips.Length)];
        sfxSource.PlayOneShot(clip);
    }
}