using UnityEngine;

public class GunController : MonoBehaviour
{
    Animator m_animator;
    [Header("Shooting Settings")]
    public GameObject bulletPrefab;
    public Transform muzzlePoint;
    public float shootRate = 0.5f;
    public float bulletSpeed = 50f;
    public float maxRange = 1000f;

    [Header("Effects (Optional)")]
    public ParticleSystem muzzleFlash;
    public AudioClip shootSound;

    private float nextShootTime;
    private AudioSource audioSource;
    private Camera mainCamera;

    void Start()
    {
        m_animator = GetComponent<Animator>();
        mainCamera = Camera.main;
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetMouseButton(0) && Time.time >= nextShootTime)
        {
            // Trigger animasi shoot
            if (m_animator != null)
            {
                m_animator.SetTrigger("Shoot"); // ← INI CARA YANG BENAR
            }
            Shoot();
            nextShootTime = Time.time + shootRate;
        }
    }

    void Shoot()
    {
    // Raycast untuk deteksi target
    Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
    RaycastHit hit;
    Vector3 targetPoint;

    if (Physics.Raycast(ray, out hit, maxRange))
    {
        targetPoint = hit.point;
        Debug.Log($"🎯 Raycast hit: {hit.collider.gameObject.name} at {hit.point}"); // ← DEBUG
    }
    else
    {
        // Jika tidak kena apa-apa, target di ujung range
        targetPoint = ray.GetPoint(maxRange);
    }

    // Spawn peluru di muzzle point
    GameObject bullet = Instantiate(bulletPrefab, muzzlePoint.position, Quaternion.identity);
    
    // Rotasi peluru menghadap target
    Vector3 direction = (targetPoint - muzzlePoint.position).normalized;
    bullet.transform.rotation = Quaternion.LookRotation(direction);

    // ★ Setup peluru LANGSUNG setelah spawn (INI PENTING!)
    ShotBehavior shotBehavior = bullet.GetComponent<ShotBehavior>();
    if (shotBehavior != null)
    {
        shotBehavior.Initialize(targetPoint, bulletSpeed); // ← GANTI jadi Initialize
    }

    // Efek muzzle flash (opsional)
    if (muzzleFlash != null)
    {
        muzzleFlash.Play();
    }

    // Sound effect (opsional)
    if (shootSound != null && audioSource != null)
    {
        audioSource.PlayOneShot(shootSound);
    }
  }
}