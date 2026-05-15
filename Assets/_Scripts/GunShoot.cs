using UnityEngine;

public class GunShoot : MonoBehaviour
{
    [Header("Basic Settings")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.5f;
    public float damage = 20f;

    [Header("Special Abilities Control")]
    public bool piercingBullet = false;   // Bật/Tắt xuyên thấu cho súng này
    public bool explosiveBullet = false;  // Bật/Tắt nổ cho súng này
    public float explosionRange = 2f;     // Bán kính nổ riêng của súng này
    public float explosionDmg = 10f;      // Sát thương nổ riêng của súng này

    private float nextFireTime;

    void Update()
    {
        if (Input.GetKey(KeyCode.K) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        if (bulletPrefab != null && firePoint != null)
        {
            GameObject bulletObj = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            Bullet bulletScript = bulletObj.GetComponent<Bullet>();

            if (bulletScript != null)
            {
                // TRUYỀN TẤT CẢ THÔNG SỐ TỪ SÚNG SANG ĐẠN
                bulletScript.damage = damage;
                bulletScript.isPiercing = piercingBullet;
                bulletScript.isExplosive = explosiveBullet;
                bulletScript.explosionRadius = explosionRange;
                bulletScript.explosionDamage = explosionDmg;

                // Thiết lập hướng bay (dựa vào Player cha)
                int dir = transform.root.localScale.x > 0 ? 1 : -1;
                bulletScript.SetupDirection(dir);
            }
        }
    }
}