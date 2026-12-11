using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(ParticleSystem))]
internal sealed class PooledBanditParticles : MonoBehaviour
{
    private ParticleSystem particles;
    private IObjectPool<PooledBanditParticles> pool;
    private float remainingTime;

    private void Awake()
    {
        particles = GetComponent<ParticleSystem>();
    }

    internal void Play(Vector3 position, Quaternion rotation, float lifetime,
        IObjectPool<PooledBanditParticles> owner)
    {
        pool = owner;
        remainingTime = lifetime;
        transform.SetPositionAndRotation(position, rotation);
        gameObject.SetActive(true);
        particles.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        particles.Play(false);
    }

    private void Update()
    {
        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            particles.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            pool.Release(this);
        }
    }
}
