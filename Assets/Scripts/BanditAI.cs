using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class BanditNavMeshAI : MonoBehaviour
{
    public Transform playerTransform;
    public float shootingRange = 15f;
    public float stopDistance = 10f;
    public float damagePerSecond = 5f;
    
    [Header("Шансы и Дистанция")]
    [Range(0f, 1f)]
    public float accuracySpread = 2f; // Радиус разброса (чем выше, тем чаще мажет)
    public float despawnDistance = 100f; // Дистанция для удаления

    [Header("Настройки лошади")]
    public float maxSpeed = 12f;
    public float acceleration = 8f;

    [Header("Эффекты")]
    public GameObject sparkPrefab; // Префаб искр (Particle System)
    public Transform firePoint;    // Точка, откуда вылетает пуля (например, дуло ружья)
    [Header("Анимации")]
    public Animator horseAnimator;
    public Animator cowboyAnimator;
    // Коэффициент, чтобы подогнать скорость анимации под визуальный шаг
    public float animSpeedMultiplier = 1f;

    private NavMeshAgent agent;
    private CarDamageSystem playerHealth;
    public float shotCooldown = 3f;
    private float nextShotTime;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = maxSpeed;
        agent.acceleration = acceleration;
        agent.stoppingDistance = stopDistance;

        if (playerTransform != null)
        {
            playerHealth = playerTransform.GetComponentInParent<CarDamageSystem>();
        }
    }

    void Update()
    {
        if (playerTransform == null) return;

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
        if (horseAnimator != null) horseAnimator.SetFloat("Speed", normalizedSpeed);
        if (cowboyAnimator != null) cowboyAnimator.SetFloat("Speed", normalizedSpeed);

        agent.SetDestination(playerTransform.position);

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
            
            // 1. Берем точку на машине и добавляем к ней случайное смещение
            Vector3 randomOffset = Random.insideUnitSphere * accuracySpread;
            Vector3 targetPos = (playerTransform.position + Vector3.up * 0.5f) + randomOffset;
            
            Vector3 direction = (targetPos - shootOrigin).normalized;

            RaycastHit hit;
            // 2. Пускаем луч в сторону этой "кривой" цели
            if (Physics.Raycast(shootOrigin, direction, out hit, shootingRange))
            {
                // Проверяем, попали ли в машину
                if (hit.transform.root == playerTransform.root) 
                {
                    if (playerHealth != null)
                    {
                        playerHealth.ApplyDamage(damagePerSecond);
                        SpawnSparks(hit.point, hit.normal);
                        Debug.Log("Бандит попал!");
                    }
                }
                else 
                {
                    // Если попали во что-то другое — всё равно спавним искры (например, на камне или дороге)
                    SpawnSparks(hit.point, hit.normal);
                    Debug.Log("Бандит промахнулся и попал в " + hit.transform.name);
                }
            }
            else 
            {
                // Если луч вообще никуда не попал (улетел в небо)
                Debug.Log("Бандит выстрелил в молоко!");
            }
            
            nextShotTime = Time.time + shotCooldown;
        }
        
        // Поворот к игроку остается прежним
        LookAtPlayer();
    }

    // Вынес спавн искр в отдельный метод для чистоты кода
    void SpawnSparks(Vector3 point, Vector3 normal)
    {
        if (sparkPrefab != null)
        {
            GameObject sparks = Instantiate(sparkPrefab, point, Quaternion.LookRotation(normal));
            Destroy(sparks, 1f);
        }
    }
        
    void LookAtPlayer()
    {
        // Плавный поворот к игроку
        Vector3 lookDir = (playerTransform.position - transform.position).normalized;
        lookDir.y = 0;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), Time.deltaTime * 5f);
    }
}