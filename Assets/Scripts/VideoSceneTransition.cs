using UnityEngine;
using UnityEngine.Video;

public class VideoSceneTransition : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string nextSceneName = "Level1"; // Имя сцены для загрузки
    
    // Ссылка на твой скрипт перехода (если он есть в сцене)
    // Либо можно просто вызвать SceneManager напрямую
    public TumbleweedTransition transitionScript; 

    void OnEnable()
    {
        // Подписываемся на событие окончания видео
        videoPlayer.loopPointReached += OnVideoFinished;

        if (transitionScript == null) transitionScript = FindAnyObjectByType<TumbleweedTransition>();
    }

    void OnDisable()
    {
        // Отписываемся при выключении, чтобы не было ошибок памяти
        videoPlayer.loopPointReached -= OnVideoFinished;
    }

    void Update()
    {
        if (Input.anyKeyDown) transitionScript.LoadScene(nextSceneName);
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("Видео закончилось, запускаем переход!");
        
        if (transitionScript != null)
        {
            // Вызываем твой метод из TransitionCanvas
            transitionScript.LoadScene(nextSceneName);
        }
        else
        {
            // Если скрипта перехода нет, просто грузим сцену
            UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneName);
        }
    }
}