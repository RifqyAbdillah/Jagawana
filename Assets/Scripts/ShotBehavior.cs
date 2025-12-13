using UnityEngine;

public class ShotBehavior : MonoBehaviour
{
    [HideInInspector]
    public Vector3 m_target;
    public float speed = 50f;
    public float maxLifetime = 5f;

    private bool hasTarget = false;
    private Rigidbody rb;
    private float spawnTime;
    private bool isInitialized = false; // ★ Flag baru

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        
        rb.useGravity = false;
        rb.isKinematic = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        
        spawnTime = Time.time;
    }

    void Update()
    {
        // ★ JANGAN lakukan apa-apa sampai target di-set
        if (!isInitialized || !hasTarget)
        {
            return;
        }

        // Auto destroy jika terlalu lama
        if (Time.time - spawnTime > maxLifetime)
        {
            Debug.Log("Bullet timeout");
            Destroy(gameObject);
            return;
        }

        Vector3 direction = (m_target - transform.position).normalized;
        float distance = Vector3.Distance(transform.position, m_target);

        // ★ Jarak explode lebih kecil dan hanya jika tidak ada collision
        if (distance < 0.2f)
        {
            Debug.Log("Bullet reached target (missed)");
            explode();
            return;
        }

        // Gerakkan bullet
        float step = speed * Time.deltaTime;
        rb.MovePosition(transform.position + direction * step);
        
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    public void Initialize(Vector3 target, float bulletSpeed)
    {
        m_target = target;
        speed = bulletSpeed;
        hasTarget = true;
        isInitialized = true; // ★ Set flag
        
        float distance = Vector3.Distance(transform.position, target);
        Debug.Log($"✓ Bullet initialized - Target: {target}, Distance: {distance:F2}m, Speed: {speed}");
    }

    // ★ Tetap support cara lama untuk backward compatibility
    public void setTarget(Vector3 target)
    {
        m_target = target;
        hasTarget = true;
        isInitialized = true;
        
        Debug.Log($"Bullet target set to: {target}");
    }

    void explode()
    {
        Destroy(gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"★★★ COLLISION! Bullet hit: {collision.gameObject.name} ★★★");
        
        // Cek HunterHealth
        HunterHealth hunter = collision.collider.GetComponent<HunterHealth>();
        if(hunter != null)
        {
            Debug.Log("✓✓✓ HunterHealth FOUND! Dealing 20 damage!");
            hunter.TakeDamage(20f);
        }
        else
        {
            Debug.LogWarning($"No HunterHealth on {collision.gameObject.name}");
        }
        explode();
    }
}