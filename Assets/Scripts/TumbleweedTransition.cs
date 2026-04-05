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
            screenWidth = Screen.width;
            
            // Исходное состояние
            tumbleweed.anchoredPosition = new Vector2(screenWidth, 0);
            Color c = fadeImage.color;
            c.a = 0;
            fadeImage.color = c;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LoadScene(string sceneName)
    {
        if (isTransitioning) return;
        StartCoroutine(TransitionSequence(sceneName));
    }

    IEnumerator TransitionSequence(string sceneName)
    {
        isTransitioning = true;

        // --- ЧАСТЬ 1: Катимся к центру и одновременно затемняем ---
        float elapsed = 0;
        while (tumbleweed.anchoredPosition.x > 0)
        {
            MoveTumbleweed(-rollSpeed * Time.deltaTime);
            
            // Плавное затемнение по мере приближения к центру
            elapsed += Time.deltaTime;
            SetFadeAlpha(Mathf.Lerp(0, 1, elapsed / (screenWidth / (rollSpeed)))); 
            yield return null;
        }
        
        tumbleweed.anchoredPosition = Vector2.zero;
        SetFadeAlpha(1); // Гарантируем полную темноту

        // --- ЧАСТЬ 2: Загрузка ---
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        // Небольшая пауза в темноте, чтобы игрок выдохнул
        yield return new WaitForSeconds(0.2f);

        // --- ЧАСТЬ 3: Катимся влево и высветляем ---
        elapsed = 0;
        while (tumbleweed.anchoredPosition.x > -screenWidth)
        {
            MoveTumbleweed(-rollSpeed * Time.deltaTime);
            
            elapsed += Time.deltaTime;
            SetFadeAlpha(Mathf.Lerp(1, 0, elapsed / (screenWidth / (rollSpeed * 2))));
            yield return null;
        }

        // Сброс для следующего раза
        tumbleweed.anchoredPosition = new Vector2(screenWidth, 0);
        SetFadeAlpha(0);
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
}