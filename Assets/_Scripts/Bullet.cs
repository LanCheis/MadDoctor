using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Bullet Stats")]
    public float speed = 15f;
    public float damage = 30f;
    public float lifetime = 2f; 
    
    [Header("Special Abilities")]
    [Tooltip("Tích vào để đạn bay xuyên qua quái (Dùng cho súng Wave)")]
    public bool isPiercing = false; 
    
    [Header("Explosion Settings (Heavy Gun)")]
    [Tooltip("Tích vào để đạn nổ gây sát thương vùng khi chạm quái")]
    public bool isExplosive = false;
    public float explosionRadius = 2f;
    public float explosionDamage = 15f;

    [Header("Visual Effects")]
    [Tooltip("Kéo Prefab hiệu ứng khói (Smoke Explosion) vào đây")]
    public GameObject explosionEffectPrefab; 

    private int flyDirection = 1; 

    void Start()
    {
        // Tự hủy sau một khoảng thời gian để tránh rác bộ nhớ
        Destroy(gameObject, lifetime); 
    }

    void Update()
    {
        // Bay theo hướng Vector2.right
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    public void SetupDirection(int direction)
    {
        flyDirection = direction;
        
        if (direction < 0)
        {
            transform.rotation = Quaternion.Euler(0, 180f, 0);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        if (hitInfo.CompareTag("Enemy"))
        {
            Enemy enemy = hitInfo.GetComponent<Enemy>();
            
            if (enemy != null) 
            {
                enemy.TakeDamage(damage);
            }
            
            // Nếu là đạn nổ thì thực hiện nổ và tạo hiệu ứng khói
            if (isExplosive)
            {
                Explode();
            }

            if (!isPiercing) 
            {
                Destroy(gameObject); 
            }
        }
    }

    void Explode()
    {
        // 1. TẠO HIỆU ỨNG KHÓI TẠI VỊ TRÍ VA CHẠM
        if (explosionEffectPrefab != null)
        {
            // Sinh ra Prefab khói tại vị trí viên đạn, giữ nguyên góc quay
            Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
        }

        // 2. GÂY SÁT THƯƠNG DIỆN RỘNG (Logic cũ của bạn)
        Collider2D[] objectsInRange = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        
        foreach (Collider2D col in objectsInRange)
        {
            if (col.CompareTag("Enemy"))
            {
                Enemy e = col.GetComponent<Enemy>();
                if (e != null) 
                {
                    e.TakeDamage(explosionDamage);
                }
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}