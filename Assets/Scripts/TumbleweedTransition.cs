using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class TumbleweedTransition : MonoBehaviour
{
    public static TumbleweedTransition Instance;

    [Header("Ссылки")]
    public RectTransform tumbleweed; 
    public Image fadeImage; // Перетащи сюда черную панель
    private Canvas canvas;

    [Header("Настройки")]
    public float rollSpeed = 800f;   
    public float rotationSpeed = 500f; 
    public float fadeDuration = 0.5f; // Скорость появления темноты
    
    private float screenWidth;
    private bool isTransitioning = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            // ВАЖНО: берем ширину из RectTransform канваса, а не из Screen.width
            RectTransform canvasRect = GetComponent<RectTransform>();
            screenWidth = canvasRect.rect.width; 
            
            canvas = GetComponent<Canvas>();
            
            // Смещаем куст чуть дальше ширины, чтобы он точно спрятался (запас +10%)
            tumbleweed.anchoredPosition = new Vector2(screenWidth * 1f, 0); 
            ResetState();
            
            Color c = fadeImage.color;
            c.a = 0;
            fadeImage.color = c;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void ResetState()
    {
        tumbleweed.anchoredPosition = new Vector2(screenWidth * 1f, 0);
        SetFadeAlpha(0);
        canvas.sortingOrder = 0;
    }

    public void LoadScene(string sceneName)
    {
        if (isTransitioning) return;
        StartCoroutine(TransitionSequence(sceneName));
    }

    IEnumerator TransitionSequence(string sceneName)
    {
        isTransitioning = true;
        canvas.sortingOrder = 10;

        float duration = 1.0f; // Время, за которое куст докатится до центра
        float elapsed = 0;
        Vector2 startPos = new Vector2(screenWidth * 1f, 0);

        // --- К центру ---
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime; // Используем unscaled для работы в паузе
            float t = elapsed / duration;
            
            tumbleweed.anchoredPosition = Vector2.Lerp(startPos, Vector2.zero, t);
            tumbleweed.Rotate(0, 0, rotationSpeed * Time.unscaledDeltaTime);
            SetFadeAlpha(t);
            yield return null;
        }

        // --- Загрузка ---
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        while (!asyncLoad.isDone)
        {
            tumbleweed.Rotate(0, 0, rotationSpeed * Time.unscaledDeltaTime);
            yield return null;
        }

        // --- Укатываемся влево ---
        elapsed = 0;
        Vector2 endPos = new Vector2(-screenWidth * 1f, 0);
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration;
            
            tumbleweed.anchoredPosition = Vector2.Lerp(Vector2.zero, endPos, t);
            tumbleweed.Rotate(0, 0, rotationSpeed * Time.unscaledDeltaTime);
            SetFadeAlpha(1 - t);
            yield return null;
        }

        ResetState();
        isTransitioning = false;
    }

    void SetFadeAlpha(float alpha)
    {
        Color c = fadeImage.color;
        c.a = alpha;
        fadeImage.color = c;
    }

    void MoveTumbleweed(float deltaX)
    {
        tumbleweed.anchoredPosition += new Vector2(deltaX, 0);
        tumbleweed.Rotate(0, 0, -deltaX * (rotationSpeed / rollSpeed));
    }

    public void QuitGame()
    {
        Debug.Log("Выход из игры..."); // Чтобы видеть работу в консоли Unity
        Application.Quit();

        // Если тестируешь в самом редакторе Unity, эта строка остановит игру
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}