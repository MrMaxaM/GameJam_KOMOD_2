using UnityEngine;
using UnityEngine.AI;

public class RabbitAI : MonoBehaviour
{
    [Header("Настройки движения")]
    public float wanderRadius = 10f;  // Дистанция, на которую он может убежать
    public float idleTimeMin = 2f;    // Минимум времени на одном месте
    public float idleTimeMax = 5f;    // Максимум времени на одном месте

    [Header("Ссылки")]
    public NavMeshAgent agent;
    public Animator animator;

    private float timer;
    private bool isIdle = true;

    void Start()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        
        timer = Random.Range(idleTimeMin, idleTimeMax);
    }

    void Update()
    {
        // 1. Синхронизация с аниматором
        // Передаем скорость: 0 — сидит, >0 — прыгает
        float speed = agent.velocity.magnitude;
        animator.SetFloat("speed", speed);

        if (isIdle)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                GoToNewPoint();
            }
        }
        else
        {
            // Проверяем, дошел ли кролик до точки
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                StartIdle();
            }
        }
    }

    void GoToNewPoint()
    {
        Vector3 randomDirection = Random.insideUnitSphere * wanderRadius;
        randomDirection += transform.position;
        
        NavMeshHit hit;
        // Ищем ближайшую точку на NavMesh, чтобы кролик не пытался прыгнуть в стену
        if (NavMesh.SamplePosition(randomDirection, out hit, wanderRadius, 1))
        {
            agent.SetDestination(hit.position);
            isIdle = false;
        }
    }

    void StartIdle()
    {
        isIdle = true;
        timer = Random.Range(idleTimeMin, idleTimeMax);
    }
}