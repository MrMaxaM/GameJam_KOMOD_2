using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(LineRenderer))]
public class BulletTracer : MonoBehaviour
{
    private LineRenderer line;
    private IObjectPool<BulletTracer> pool;
    private Color initialStartColor;
    private Color initialEndColor;
    private float timer = 0;
    public float lifeTime = 0.2f; // Как долго виден след

    void Awake()
    {
        line = GetComponent<LineRenderer>();
        initialStartColor = line.startColor;
        initialEndColor = line.endColor;
    }

    public void Setup(Vector3 start, Vector3 end, IObjectPool<BulletTracer> owner = null)
    {
        pool = owner;
        line.SetPosition(0, start);
        line.SetPosition(1, end);
        line.startColor = initialStartColor;
        line.endColor = initialEndColor;
        timer = lifeTime;
        gameObject.SetActive(true);
    }

    void Update()
    {
        timer -= Time.deltaTime;
        
        // Постепенно делаем линию прозрачнее или тоньше
        float alpha = timer / lifeTime;
        Color c = line.startColor;
        c.a = alpha;
        line.startColor = c;
        line.endColor = c;

        if (timer <= 0)
        {
            if (pool != null) pool.Release(this);
            else Destroy(gameObject);
        }
    }
}
