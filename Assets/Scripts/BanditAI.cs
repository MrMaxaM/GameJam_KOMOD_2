using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class BanditNavMeshAI : MonoBehaviour
{
    public Transform playerTransform;
    public float shootingRange = 15f;    // Дистанция, с которой он начинает палить
    public float stopDistance = 10f;    // Ближе этого он не подходит
    public float damagePerSecond = 5f;  // Сколько ХП отнимает в секунду
    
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
        
        // Настраиваем агента под лошадь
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

        // 1. Обновляем цель (едем к игроку)
        agent.SetDestination(playerTransform.position);

        // 2. Логика стрельбы
        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        if (distanceToPlayer <= shootingRange)
        {
            ShootAtPlayer();
        }
    }

    void ShootAtPlayer()
    {
        if (Time.time >= nextShotTime)
        {
            if (playerHealth != null)
            {
                // Наносим урон через твою систему
                playerHealth.ApplyDamage(damagePerSecond);
                
                // Здесь можно спавнить эффект вспышки выстрела
                Debug.Log("Бандит попал по машине!");
            }
            nextShotTime = Time.time + shotCooldown;
        }
        
        // Поворачиваем лошадь лицом к игроку, даже если она стоит
        Vector3 direction = (playerTransform.position - transform.position).normalized;
        direction.y = 0;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 5f);
    }
}