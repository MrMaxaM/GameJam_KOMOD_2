using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using VehicleBehaviour;
using UnityEngine.Pool;

public class BanditController : MonoBehaviour
{
    public WheelVehicle playerVehicle;
    public GameObject banditPrefab;
    
    [Header("Настройки спавна")]
    public float speedThreshold = 40f; // Скорость ниже которой начинаем проверку (км/ч)
    public float maxSpawnChance = 0.3f; // Макс вероятность при полной остановке (0.3 = 30%)
    public float spawnDistanceBehind = 30f; // На каком расстоянии сзади спавнить
    
    private readonly List<BanditNavMeshAI> activeBandits = new List<BanditNavMeshAI>();
    private readonly Dictionary<GameObject, ObjectPool<BulletTracer>> tracerPools =
        new Dictionary<GameObject, ObjectPool<BulletTracer>>();
    private readonly Dictionary<GameObject, ObjectPool<PooledBanditParticles>> particlePools =
        new Dictionary<GameObject, ObjectPool<PooledBanditParticles>>();

    void OnEnable()
    {
        StartCoroutine(SpawnRoutine());
    }

    void OnDisable()
    {
        StopAllCoroutines();
    }

    IEnumerator SpawnRoutine()
    {
        while (activeBandits.Count == 0)
        {
            // Проверяем скорость только между встречами.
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
                ai.EffectOwner = this;
                ai.Removed += OnBanditRemoved;
                
                activeBandits.Add(ai);
            }
        }

        SoundManager.Instance.PlaySFX(SoundManager.Instance.horseSound);
    }

    private void OnBanditRemoved(BanditNavMeshAI bandit)
    {
        bandit.Removed -= OnBanditRemoved;
        activeBandits.Remove(bandit);
        if (activeBandits.Count == 0 && isActiveAndEnabled && gameObject.scene.isLoaded)
            StartCoroutine(SpawnRoutine());
    }

    private void OnDestroy()
    {
        foreach (BanditNavMeshAI bandit in activeBandits)
            bandit.Removed -= OnBanditRemoved;
    }

    internal void SpawnTracer(GameObject prefab, Vector3 start, Vector3 end)
    {
        if (!tracerPools.TryGetValue(prefab, out var pool))
        {
            pool = new ObjectPool<BulletTracer>(
                () => Instantiate(prefab, transform, true).GetComponent<BulletTracer>(),
                actionOnRelease: tracer => tracer.gameObject.SetActive(false),
                actionOnDestroy: tracer => Destroy(tracer.gameObject),
                defaultCapacity: 2,
                maxSize: 8);
            tracerPools.Add(prefab, pool);
        }

        pool.Get().Setup(start, end, pool);
    }

    internal bool TrySpawnParticles(GameObject prefab, Vector3 position, Quaternion rotation, float lifetime)
    {
        if (!particlePools.TryGetValue(prefab, out var pool))
        {
            // Пул рассчитан на текущие префабы с одной системой частиц на корне.
            if (prefab.transform.childCount != 0 || !prefab.TryGetComponent<ParticleSystem>(out var particles)
                || !prefab.activeSelf || !particles.main.playOnAwake
                || particles.main.stopAction != ParticleSystemStopAction.None)
                return false;

            pool = new ObjectPool<PooledBanditParticles>(
                () => Instantiate(prefab, transform).AddComponent<PooledBanditParticles>(),
                actionOnRelease: effect => effect.gameObject.SetActive(false),
                actionOnDestroy: effect => Destroy(effect.gameObject),
                defaultCapacity: 2,
                maxSize: 8);
            particlePools.Add(prefab, pool);
        }

        pool.Get().Play(position, rotation, lifetime, pool);
        return true;
    }
}
