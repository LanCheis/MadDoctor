using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 10f;
    public float damage = 20f;
    public float lifetime = 3f; 
    
    // MỚI: Biến lưu hướng bay (1 là phải, -1 là trái)
    private float moveDirection = 1f; 

    private void Start()
    {
        // Hẹn giờ tự hủy
        Destroy(gameObject, lifetime);

        // MỚI: Dò tìm Player lúc đạn vừa sinh ra
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            // Nếu Player nằm bên TRÁI viên đạn
            if (player.transform.position.x < transform.position.x)
            {
                moveDirection = -1f; // Đảo hướng bay sang trái
                
                // Đảo luôn chiều hình ảnh viên đạn (nếu đạn của bạn có hình mũi tên)
                Vector3 scale = transform.localScale;
                scale.x = -scale.x;
                transform.localScale = scale;
            }
        }
    }

    private void Update()
    {
        // MỚI: Nhân thêm moveDirection vào công thức bay
        transform.Translate(Vector2.right * moveDirection * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger) return;
        if (other.CompareTag("Enemy") || other.CompareTag("EnemyBullet")) return;

        if (other.CompareTag("Player"))
        {
            PlayerHealth player = other.GetComponent<PlayerHealth>();
            if (player != null) player.TakeDamage(damage);
            Destroy(gameObject);
        }
        else 
        {
            Destroy(gameObject);
        }
    }
}