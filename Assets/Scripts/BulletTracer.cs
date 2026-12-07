using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class BulletTracer : MonoBehaviour
{
    private LineRenderer line;
    private float timer = 0;
    public float lifeTime = 0.2f; // Как долго виден след

    void Awake()
    {
        line = GetComponent<LineRenderer>();
    }

    public void Setup(Vector3 start, Vector3 end)
    {
        line.SetPosition(0, start);
        line.SetPosition(1, end);
        timer = lifeTime;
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

        if (timer <= 0) Destroy(gameObject);
    }
}