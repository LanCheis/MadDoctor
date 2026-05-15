using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("Death Settings")]
    public float deathDelay = 6f;

    [Header("UI Elements")]
    public Image playerHealthFill; 
    public GameObject gameOverPanel; 

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
        
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    public void Heal(float percentage)
    {
        float amountToHeal = maxHealth * percentage;
        currentHealth += amountToHeal;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth); 
        UpdateHealthUI();
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth); 
        UpdateHealthUI();

        StartCoroutine(FlashRed());

        // Tìm Animator ở súng đang bật để chạy GetHit
        Animator activeAnim = GetComponentInChildren<Animator>();
        if (activeAnim != null) activeAnim.SetTrigger("GetHit");

        if (currentHealth <= 0) Die();
    }

    private IEnumerator FlashRed()
    {
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            sr.color = Color.white;
        }
    }

    private void UpdateHealthUI()
    {
        if (playerHealthFill != null)
        {
            playerHealthFill.fillAmount = currentHealth / maxHealth;
        }
    }

    private void Die()
    {
        // ĐÃ SỬA: Tìm Animator ở cục con (khẩu súng đang bật) thay vì cục cha
        Animator activeAnim = GetComponentInChildren<Animator>();
        if (activeAnim != null) activeAnim.SetTrigger("Die");

        // Tắt script di chuyển để xác không trượt trên sàn
        PlayerController movement = GetComponent<PlayerController>();
        if (movement != null) movement.enabled = false;

        // Hiển thị Game Over sau một khoảng thời gian
        Invoke("ShowGameOver", deathDelay);
    }

    private void ShowGameOver()
    {
        if (GameManager.Instance != null) GameManager.Instance.TriggerGameOver();
    }
}