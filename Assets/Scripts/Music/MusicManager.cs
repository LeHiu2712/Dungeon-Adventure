using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [System.Serializable]
    public struct SceneMusic
    {
        public string sceneName;
        public AudioClip bgmClip;
        [Range(0f, 1f)] public float volume;
    }

    [Header("Audio")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private List<SceneMusic> sceneMusicList = new List<SceneMusic>();
    [SerializeField] private float fadeDuration = 0.5f;

    private Coroutine fadeRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (musicSource == null)
        {
            musicSource = GetComponent<AudioSource>();
        }

        if (musicSource != null)
        {
            musicSource.loop = true;
            musicSource.playOnAwake = false;
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        PlayMusicForScene(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    public void PlayMusicForScene(string sceneName)
    {
        if (musicSource == null) return;

        foreach (var entry in sceneMusicList)
        {
            if (entry.sceneName == sceneName)
            {
                // Nếu đúng clip đang phát thì chỉ cập nhật volume, không phát lại từ đầu
                if (musicSource.clip == entry.bgmClip && musicSource.isPlaying)
                {
                    musicSource.volume = entry.volume;
                    return;
                }

                if (fadeRoutine != null) StopCoroutine(fadeRoutine);
                fadeRoutine = StartCoroutine(SwitchMusicCoroutine(entry.bgmClip, entry.volume));
                return;
            }
        }

        // Nếu Scene không có trong danh sách thì tắt nhạc nền
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(SwitchMusicCoroutine(null, 0f));
    }

    private IEnumerator SwitchMusicCoroutine(AudioClip newClip, float targetVolume)
    {
        if (musicSource.isPlaying && fadeDuration > 0f)
        {
            float startVol = musicSource.volume;
            float t = 0f;
            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                musicSource.volume = Mathf.Lerp(startVol, 0f, t / fadeDuration);
                yield return null;
            }
        }

        musicSource.Stop();
        musicSource.clip = newClip;

        if (newClip == null) yield break;

        musicSource.Play();

        if (fadeDuration > 0f)
        {
            float t = 0f;
            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                musicSource.volume = Mathf.Lerp(0f, targetVolume, t / fadeDuration);
                yield return null;
            }
        }

        musicSource.volume = targetVolume;
    }
}