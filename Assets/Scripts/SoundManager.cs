using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Настройки")]
    public AudioSource sfxSource; // Источник для эффектов (без зацикливания)
    public AudioSource musicSource; // Источник для музыки (с зацикливанием)

    [Header("Звуковые клипы")]
    public AudioClip hitSound;
    public AudioClip cowboyDeathSound;
    public AudioClip crashSound;
    public AudioClip gunShotSound;
    public AudioClip repairSound;
    public AudioClip horseSound;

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
}