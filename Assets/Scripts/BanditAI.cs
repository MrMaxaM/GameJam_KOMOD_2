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
    public float hitChance = 0.4f; // 40% шанс попадания при каждом выстреле
    public float despawnDistance = 100f; // Дистанция для удаления

    [Header("Настройки лошади")]
    public float maxSpeed = 12f;
    public float acceleration = 8f;

    private NavMeshAgent agent;
    private CarDamageSystem playerHealth;
    private float shotCooldown = 1f;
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
            // Проверка шанса попадания
            if (Random.value <= hitChance)
            {
                if (playerHealth != null)
                {
                    playerHealth.ApplyDamage(damagePerSecond);
                    Debug.Log("Бандит попал!");
                }
            }
            else
            {
                Debug.Log("Бандит промахнулся!");
            }
            
            nextShotTime = Time.time + shotCooldown;
        }
        
        Vector3 direction = (playerTransform.position - transform.position).normalized;
        direction.y = 0;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 5f);
    }
}