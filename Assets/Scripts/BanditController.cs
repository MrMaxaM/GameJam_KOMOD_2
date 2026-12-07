using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using VehicleBehaviour;

public class BanditController : MonoBehaviour
{
    public WheelVehicle playerVehicle;
    public GameObject banditPrefab;
    
    [Header("Настройки спавна")]
    public float speedThreshold = 40f; // Скорость ниже которой начинаем проверку (км/ч)
    public float maxSpawnChance = 0.3f; // Макс вероятность при полной остановке (0.3 = 30%)
    public float spawnDistanceBehind = 30f; // На каком расстоянии сзади спавнить
    
    private List<GameObject> activeBandits = new List<GameObject>();
    private bool isCheckingSpawn = true;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            // 1. Ждем, пока текущие бандиты не исчезнут
            yield return new WaitUntil(() => activeBandits.Count == 0);
            
            // 2. Проверяем скорость каждую секунду
            yield return new WaitForSeconds(1f);
            
            float currentSpeed = playerVehicle.Speed;

            if (currentSpeed < speedThreshold)
            {
                // Рассчитываем вероятность: чем медленнее, тем выше шанс
                // Формула: (1 - отношение_скоростей) * макс_шанс
                float currentChance = (1f - (Mathf.Max(0, currentSpeed) / speedThreshold)) * maxSpawnChance;

                if (Random.value <= currentChance)
                {
                    SpawnBanditGroup();
                }
            }
        }
    }

    void SpawnBanditGroup()
    {
        int count = Random.Range(1, 3); // Либо 1, либо 2
        
        for (int i = 0; i < count; i++)
        {
            // Определяем позицию сзади игрока с небольшим разбросом
            Vector3 spawnPos = playerVehicle.transform.position 
                             - playerVehicle.transform.forward * spawnDistanceBehind 
                             + playerVehicle.transform.right * Random.Range(-5f, 5f);
            
            // Важно: чтобы NavMeshAgent не тупил, лучше спавнить на самой сетке
            UnityEngine.AI.NavMeshHit hit;
            if (UnityEngine.AI.NavMesh.SamplePosition(spawnPos, out hit, 10f, UnityEngine.AI.NavMesh.AllAreas))
            {
                GameObject bandit = Instantiate(banditPrefab, hit.position, Quaternion.identity);
                TalkManager.Instance.SayComment("Сзади! Газ в пол!");
                
                // Настраиваем бандита
                BanditNavMeshAI ai = bandit.GetComponent<BanditNavMeshAI>();
                ai.playerTransform = playerVehicle.transform;
                
                activeBandits.Add(bandit);
            }
        }

        SoundManager.Instance.PlaySFX(SoundManager.Instance.horseSound);
    }

    void Update()
    {
        // Очищаем список от удаленных (убитых или диспавнутых) бандитов
        activeBandits.RemoveAll(item => item == null);
    }
}