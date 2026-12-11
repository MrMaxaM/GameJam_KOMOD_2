using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class BanditNavMeshAI : MonoBehaviour
{
    internal event System.Action<BanditNavMeshAI> Removed;
    internal BanditController EffectOwner { get; set; }
    private static readonly int SpeedParameter = Animator.StringToHash("Speed");

    private void OnDestroy()
    {
        Removed?.Invoke(this);
    }

    public Transform playerTransform;
    public float shootingRange = 15f;
    public float stopDistance = 10f;
    public float damagePerSecond = 5f;
    public float shotCooldown = 3f;
    
    [Header("Шансы и Дистанция")]
    public float accuracySpread = 2f; // Радиус разброса (чем выше, тем чаще мажет)
    public float despawnDistance = 100f; // Дистанция для удаления

    [Header("Настройки лошади")]
    public float maxSpeed = 12f;
    public float acceleration = 8f;

    [Header("Эффекты")]
    public GameObject sparkPrefab; // Префаб искр (Particle System)
    public GameObject smokePrefab; 
    public GameObject tracerPrefab;
    public Transform firePoint;    // Точка, откуда вылетает пуля (например, дуло ружья)

    [Header("Анимации")]
    public Animator horseAnimator;
    public Animator cowboyAnimator;
    // Коэффициент, чтобы подогнать скорость анимации под визуальный шаг
    public float animSpeedMultiplier = 1f;

    [Header("Смерть")]
    public GameObject deathsmokePrefab; // Префаб дыма
    public float deathRotationAngle = 90f; // Угол падения
    private bool isDead = false;

    private NavMeshAgent agent;
    private CarDamageSystem playerHealth;
    private float nextShotTime;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = maxSpeed;
        agent.acceleration = acceleration;

        if (playerTransform != null)
        {
            playerHealth = playerTransform.GetComponentInParent<CarDamageSystem>();
        }
    }

    void Update()
    {
        if (playerTransform == null || isDead) return;

        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        // Проверка на диспавн
        if (distanceToPlayer > despawnDistance)
        {
            Destroy(gameObject);
            return;
        }

        // 2. СИНХРОНИЗАЦИЯ АНИМАЦИИ
        // Берем текущую физическую скорость агента
        float currentSpeed = agent.velocity.magnitude;
        
        // Вычисляем значение для параметра "speed" в аниматоре.
        // Обычно это отношение текущей скорости к максимальной.
        float normalizedSpeed = (currentSpeed / maxSpeed) * animSpeedMultiplier;

        // Передаем значение в оба аниматора
        if (horseAnimator != null) horseAnimator.SetFloat(SpeedParameter, normalizedSpeed);
        if (cowboyAnimator != null) cowboyAnimator.SetFloat(SpeedParameter, normalizedSpeed);

        // 1. Находим вектор от игрока к бандиту
        Vector3 directionFromPlayer = (transform.position - playerTransform.position).normalized;

        // 2. Рассчитываем целевую точку на окружности
        // Мы берем позицию игрока и прибавляем к ней направление, умноженное на дистанцию остановки
        Vector3 targetOrbitPosition = playerTransform.position + directionFromPlayer * stopDistance;

        // 3. Чтобы точка не висела в воздухе, если игрок подпрыгнул, или не ушла под землю
        targetOrbitPosition.y = playerTransform.position.y; 

        // 4. Отправляем агента к этой точке
        if (agent.enabled)
        {
            agent.SetDestination(targetOrbitPosition);
        }

        if (distanceToPlayer <= shootingRange)
        {
            ShootAtPlayer();
        }
    }

    void ShootAtPlayer()
    {
        if (Time.time >= nextShotTime)
        {
            Vector3 shootOrigin = (firePoint != null) ? firePoint.position : transform.position + Vector3.up;
            Vector3 randomOffset = Random.insideUnitSphere * accuracySpread;
            Vector3 targetPos = (playerTransform.position + Vector3.up * 0.5f) + randomOffset;
            Vector3 direction = (targetPos - shootOrigin).normalized;

            RaycastHit hit;
            Vector3 endPoint;

            if (Physics.Raycast(shootOrigin, direction, out hit, shootingRange))
            {
                endPoint = hit.point; // Линия до места попадания
                
                // Логика урона (оставляем твою)
                if (hit.transform.root == playerTransform.root) 
                {
                    playerHealth.ApplyDamage(damagePerSecond);
                    SpawnImpactEffect(smokePrefab, shootOrigin, Quaternion.LookRotation(-hit.normal), 2f);
                    SpawnImpactEffect(sparkPrefab, hit.point, Quaternion.LookRotation(hit.normal), 1f);
                }
            }
            else 
            {
                endPoint = shootOrigin + (direction * shootingRange); // Линия "в молоко"
            }

            // --- СПАВН СЛЕДА ---
            SpawnTracer(shootOrigin, endPoint);
            
            SoundManager.Instance.PlaySFX(SoundManager.Instance.gunShotSound);
            nextShotTime = Time.time + shotCooldown;
        }
        LookAtPlayer();
    }

    void SpawnTracer(Vector3 start, Vector3 end)
    {
        if (tracerPrefab != null)
        {
            if (EffectOwner != null)
            {
                EffectOwner.SpawnTracer(tracerPrefab, start, end);
                return;
            }

            GameObject t = Instantiate(tracerPrefab);
            t.GetComponent<BulletTracer>().Setup(start, end);
        }
    }

    private void SpawnImpactEffect(GameObject prefab, Vector3 position, Quaternion rotation, float lifetime)
    {
        if (prefab == null) return;
        if (EffectOwner != null && EffectOwner.TrySpawnParticles(prefab, position, rotation, lifetime)) return;

        Destroy(Instantiate(prefab, position, rotation), lifetime);
    }
        
    void LookAtPlayer()
    {
        // Плавный поворот к игроку
        Vector3 lookDir = (playerTransform.position - transform.position).normalized;
        lookDir.y = 0;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), Time.deltaTime * 5f);
    }

    void OnCollisionEnter(Collision collision)
    {
        // Если врезались в игрока и мы еще живы
        if (!isDead && collision.gameObject.CompareTag("Player"))
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        
        // 1. Отключаем ИИ и навигацию, чтобы бандит перестал ехать
        if (agent != null) agent.enabled = false;
        
        // 2. Делаем "Красный засвет" (как в Minecraft)
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer r in renderers)
        {
            // В URP основной цвет обычно называется _BaseColor
            if (r.material.HasProperty("_BaseColor"))
            {
                r.material.SetColor("_BaseColor", Color.red);
            }
            else
            {
                r.material.color = Color.red;
            }
        }

        // 3. Падение на бок
        StartCoroutine(SmoothDeathAnimation());

        // 4. Спавним дым
        SpawnImpactEffect(smokePrefab, transform.position + Vector3.up, Quaternion.identity, 2f);

        // 5. Звук смерти (если есть)
        SoundManager.Instance.PlayCowboyDeath();

        // 6. Удаляем бандита из мира через короткую паузу
        Destroy(gameObject, 0.5f);
    }


    IEnumerator SmoothDeathAnimation()
    {
        Quaternion startRotation = transform.localRotation;
        // Целевой поворот: текущий + 90 градусов по локальной оси Z (или X, смотря как настроена модель)
        Quaternion endRotation = startRotation * Quaternion.Euler(0, 0, deathRotationAngle);
        
        float elapsed = 0;
        float duration = 0.5f; // Время падения в секундах

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float percent = elapsed / duration;
            
            // Использу Lerp для плавного перехода между углами
            transform.localRotation = Quaternion.Lerp(startRotation, endRotation, percent);
            yield return null;
        }
    }
}
