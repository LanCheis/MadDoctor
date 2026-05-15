using System.Collections.Generic;
using UnityEngine;

public class LaserDamage : MonoBehaviour
{
    public float damagePerSecond = 50f;
    // Danh sách các kẻ địch đang nằm trong vùng laser
    private List<Enemy> enemiesInLaser = new List<Enemy>();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            if (enemy != null && !enemiesInLaser.Contains(enemy))
            {
                enemiesInLaser.Add(enemy);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.ApplyShock(0f); 
                enemiesInLaser.Remove(enemy);
            }
        }
    }

    private void Update()
    {
        // Duyệt ngược danh sách để an toàn khi xóa phần tử
        for (int i = enemiesInLaser.Count - 1; i >= 0; i--)
        {
            Enemy target = enemiesInLaser[i];
            
            // Kiểm tra xem quái còn tồn tại không (tránh lỗi nếu quái chết và bị Destroy)
            if (target != null && target.gameObject.activeInHierarchy)
            {
                // 1. Gây sát thương theo thời gian
                target.TakeDamage(damagePerSecond * Time.deltaTime);
                
                // 2. DUY TRÌ SHOCK:
                // Ta truyền vào một khoảng thời gian nhỏ (ví dụ 0.2s). 
                // Vì Update chạy liên tục mỗi frame, timer trong Enemy.cs sẽ luôn > 0 
                // giúp quái đứng yên và chạy animation giật điện liên tục.
                target.ApplyShock(0.2f); 
            }
            else
            {
                // Nếu quái đã bị xóa (do chết), dọn dẹp danh sách
                enemiesInLaser.RemoveAt(i);
            }
        }
    }

    private void OnDisable()
    {
        // Khi súng laser tắt (người chơi buông chuột), giải phóng tất cả quái
        foreach (Enemy e in enemiesInLaser)
        {
            if (e != null) e.ApplyShock(0f);
        }
        enemiesInLaser.Clear();
    }
}