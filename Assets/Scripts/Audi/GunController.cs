using UnityEngine;

public class GunController : MonoBehaviour
{
    public AudioSource sfxSource;
    public AudioClip[] shootClips;

       public void Shoot()
    {
        if (sfxSource != null && shootClips != null && shootClips.Length > 0)
        {
            sfxSource.pitch = Random.Range(0.92f, 1.08f);
            AudioClip clip = shootClips[Random.Range(0, shootClips.Length)];
            sfxSource.PlayOneShot(clip);
        }
    }
}
