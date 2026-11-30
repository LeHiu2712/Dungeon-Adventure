using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(AudioSource))]
public class BackgroundMusic : MonoBehaviour
{
    public static BackgroundMusic Instance { get; private set; }

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (Instance != null && Instance != this)
        {
            // Nếu scene mới có gắn nhạc nền khác với bài đang phát -> đổi nhạc trên Instance đang sống
            if (audioSource != null && audioSource.resource != null)
            {
                Instance.ChangeMusic(audioSource.resource, audioSource.volume, audioSource.loop);
            }

            if (audioSource != null) audioSource.Stop(); // Chặn phát lẹm 1 frame nếu bật Play On Awake
            Destroy(gameObject);
            return;
        }

        Instance = this;
        // Đảm bảo nằm ở Root trước khi gọi DontDestroyOnLoad để tránh Warning của Unity
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        if (audioSource != null && audioSource.resource != null && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    public void ChangeMusic(AudioResource newResource, float volume = 0.5f, bool loop = true)
    {
        if (audioSource == null || newResource == null) return;

        // Nếu đang phát đúng bài này rồi (ví dụ MainMenu -> SaveSlotScene) thì giữ nguyên, không phát lại từ đầu
        if (audioSource.resource == newResource && audioSource.isPlaying)
        {
            audioSource.volume = volume;
            audioSource.loop = loop;
            return;
        }

        audioSource.Stop();
        audioSource.resource = newResource;
        audioSource.volume = volume;
        audioSource.loop = loop;
        audioSource.Play();
    }

    public void StopMusic()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
}
