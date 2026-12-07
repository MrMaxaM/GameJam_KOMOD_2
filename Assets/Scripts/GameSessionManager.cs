using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using VehicleBehaviour;
using VehicleBehaviour.Utils;

public class GameSessionManager : MonoBehaviour
{
    public static GameSessionManager Instance;

    [Header("Настройки")]
    public float winSpeedThreshold = 120f; // Скорость для победы
    public string finalSceneName = "FinalScene"; // Имя сцены с титрами
    
    [Header("Ссылки")]
    public WheelVehicle vehicle;
    public CameraFollow mainCamera;
    public Transform finalCameraPos;
    public GameObject winVFX; // Эффект вспышки/огня

    private bool isEnding = false;

    void Awake()
    {
       Instance = this;
        Time.timeScale = 1f; 
    }

    void Update()
    {
        // Ручной рестарт
        if (Input.GetKeyDown(KeyCode.R)) RestartLevel();

        // Проверка скорости для победы
        if (!isEnding && vehicle.Speed > winSpeedThreshold * 0.8)
        {
            TalkManager.Instance.SayComment($"Давай, поднажми ещё немного!");
        }

        if (!isEnding && vehicle.Speed > winSpeedThreshold)
        {
            StartCoroutine(WinSequence());
        }
    }

    public void TriggerGameOver()
    {
        if (isEnding) return;
        isEnding = true;
        
        Debug.Log("Колес слишком мало! Проигрыш.");
        TalkManager.Instance.SayComment($"Ну всё, приехали!");
        vehicle.IsPlayer = false; // Отключаем ввод
        vehicle.Handbrake = true; // Останавливаем машину
        
        Invoke(nameof(RestartLevel), 3f); // Перезапуск через 3 секунды
    }

    public void RestartLevel()
    {
        TumbleweedTransition.Instance.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMenu()
    {
        TumbleweedTransition.Instance.LoadScene("Menu");
    }

    IEnumerator WinSequence()
    {
        TalkManager.Instance.ShowFinale();
        isEnding = true;
        vehicle.IsPlayer = false; // Забираем управление
        
        // 1. Отключаем физику и коллизию
        Rigidbody rb = vehicle.GetComponent<Rigidbody>();
        rb.isKinematic = true; 
        //vehicle.GetComponent<BoxCollider>().enabled = false; 

        // 2. Эффект взлета и перемещение камеры
        float duration = 5f;
        float elapsed = 0;
        
        Vector3 startCamPos = mainCamera.transform.localPosition;
        Quaternion startCamRot = mainCamera.transform.localRotation;

        mainCamera.Follow = false;
        // 3. Финальный эффект (вспышка)
        if (winVFX != null) Instantiate(winVFX, vehicle.transform.position + new Vector3(5f, 2f, 0f), Quaternion.identity, vehicle.transform);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            // Машина чуть взлетает вверх и вперед
            vehicle.transform.Translate(Vector3.up * Time.deltaTime * 2f + Vector3.forward * Time.deltaTime * 20f);
            
            // Плавное перемещение камеры в боковую точку
            mainCamera.transform.localPosition = Vector3.Lerp(startCamPos, finalCameraPos.position, t);
            mainCamera.transform.LookAt(vehicle.transform.position);

            yield return null;
        }
        
        // 4. Переход на финальную сцену
        TumbleweedTransition.Instance.LoadScene(finalSceneName);
    }
}