using UnityEngine;
using System.Collections;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Настройки")]
    public AudioSource sfxSource; // Источник для эффектов (без зацикливания)
    public AudioSource musicSource; // Источник для музыки (с зацикливанием)

    [Header("Звуковые клипы")]
    public AudioClip hitSound;
    public AudioClip crashSound;
    public AudioClip gunShotSound;
    public AudioClip repairSound;
    public AudioClip horseSound;

    private const string CowboyDeathPath = "Audio/cowboy-death";
    private AudioClip cowboyDeathSound;
    private int pendingCowboyDeaths;
    private bool loadingCowboyDeath;

    void Awake()
    {
        // Делаем синглтон, чтобы обращаться через SoundManager.Instance
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Метод для проигрывания эффекта
    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void PlayCowboyDeath()
    {
        if (cowboyDeathSound != null && cowboyDeathSound.loadState == AudioDataLoadState.Loaded)
        {
            PlaySFX(cowboyDeathSound);
            return;
        }

        pendingCowboyDeaths++;
        if (loadingCowboyDeath) return;

        loadingCowboyDeath = true;
        StartCoroutine(LoadCowboyDeath());
    }

    private IEnumerator LoadCowboyDeath()
    {
        var request = Resources.LoadAsync<AudioClip>(CowboyDeathPath);
        yield return request;

        AudioClip clip = request.asset as AudioClip;
        if (clip != null)
        {
            if (clip.loadState == AudioDataLoadState.Unloaded)
                clip.LoadAudioData();

            while (clip.loadState == AudioDataLoadState.Loading)
                yield return null;
        }

        if (clip != null && clip.loadState == AudioDataLoadState.Loaded)
        {
            cowboyDeathSound = clip;
            for (int i = 0; i < pendingCowboyDeaths; i++)
                PlaySFX(clip);
        }
        else
        {
            Debug.LogWarning($"Failed to load audio resource '{CowboyDeathPath}'.", this);
        }

        pendingCowboyDeaths = 0;
        loadingCowboyDeath = false;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        pendingCowboyDeaths = 0;
        loadingCowboyDeath = false;
    }
}
