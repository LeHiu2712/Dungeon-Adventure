using System.Collections;
using UnityEngine;
using TMPro;

public class LevelBannerUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private CanvasGroup bannerCanvasGroup;
    [SerializeField] private TextMeshProUGUI bannerText;

    [Header("Messages")]
    [SerializeField] private string bossSpawnedMessage = "BOSS HAS APPEARED!";
    [SerializeField] private Color bossSpawnedColor = new Color(0.95f, 0.20f, 0.20f, 1f);

    [SerializeField] private string levelClearedMessage = "BOSS DEFEATED! ALTAR ACTIVATED";
    [SerializeField] private Color levelClearedColor = new Color(0.30f, 0.95f, 0.55f, 1f);

    [Header("Timing")]
    [SerializeField] private float fadeDuration = 0.35f;
    [SerializeField] private float holdDuration = 2.2f;

    private Coroutine displayRoutine;

    private void Awake()
    {
        if (enemySpawner == null)
        {
            enemySpawner = FindFirstObjectByType<EnemySpawner>();
        }

        if (bannerCanvasGroup != null)
        {
            bannerCanvasGroup.alpha = 0f;
            bannerCanvasGroup.blocksRaycasts = false;
        }
    }

    private void OnEnable()
    {
        if (enemySpawner != null)
        {
            enemySpawner.OnBossSpawnedEvent += HandleBossSpawned;
            enemySpawner.OnLevelClearedEvent += HandleLevelCleared;
        }
    }

    private void OnDisable()
    {
        if (enemySpawner != null)
        {
            enemySpawner.OnBossSpawnedEvent -= HandleBossSpawned;
            enemySpawner.OnLevelClearedEvent -= HandleLevelCleared;
        }
    }

    private void HandleBossSpawned()
    {
        ShowBanner(bossSpawnedMessage, bossSpawnedColor);
    }

    private void HandleLevelCleared()
    {
        ShowBanner(levelClearedMessage, levelClearedColor);
    }

    public void ShowBanner(string message, Color color)
    {
        if (bannerText == null || bannerCanvasGroup == null) return;

        if (displayRoutine != null)
        {
            StopCoroutine(displayRoutine);
        }
        displayRoutine = StartCoroutine(BannerRoutine(message, color));
    }

    private IEnumerator BannerRoutine(string message, Color color)
    {
        bannerText.text = message;
        bannerText.color = color;

        // Fade In
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            bannerCanvasGroup.alpha = Mathf.Clamp01(t / fadeDuration);
            yield return null;
        }
        bannerCanvasGroup.alpha = 1f;

        yield return new WaitForSecondsRealtime(holdDuration);

        // Fade Out
        t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            bannerCanvasGroup.alpha = 1f - Mathf.Clamp01(t / fadeDuration);
            yield return null;
        }
        bannerCanvasGroup.alpha = 0f;
        displayRoutine = null;
    }
}
