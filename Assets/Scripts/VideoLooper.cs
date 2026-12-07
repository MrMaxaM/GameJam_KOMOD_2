using UnityEngine;
using UnityEngine.Video;

public class VideoLooper : MonoBehaviour 
{
    private VideoPlayer vp;

    void Start() 
    {
        vp = GetComponent<VideoPlayer>();
        // Подписываемся на событие окончания видео
        vp.loopPointReached += LoopVideo;
    }

    void LoopVideo(VideoPlayer source) 
    {
        // Принудительно запускаем воспроизведение заново
        source.Play();
    }
}