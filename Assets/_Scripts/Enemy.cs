using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Enemy : MonoBehaviour
{
    [Header("Base Stats")]
    public float maxHealth = 100f;
    public float normalSpeed = 2f; 
    public float stoppingDistance = 1.5f; 
    private float currentSpeed;    
    private float currentHealth;

    [Header("Attack Settings")]
    public float damageToPlayer = 20f;
    public float attackRate = 1f; 
    private float nextAttackTime = 0f;

    [Header("Ranged Settings (Optional)")]
    public bool isRanged = false;
    public GameObject bulletPrefab; 
    public Transform firePoint;
    public int shotsPerBurst = 3;   
    public float restTime = 2f;     
    public float yTolerance = 1.5f; 
    private int currentShots = 0;   
    private bool isResting = false; 
    public float bulletSpeed = 10f;

    [Header("UI")]
    public Image healthBarFill; 
    public Transform healthCanvas; 
    private Vector3 originalCanvasScale;

    private Transform playerTarget;
    private Animator anim;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    [Header("Drop Settings")]
    public GameObject healthPotionPrefab; 
    [Range(0f, 100f)]
    public float dropChance = 1f;

    [Header("Effects")]
    private float shockTimer = 0f;
    private bool isDead = false;

    private void Start()
    {
        currentHealth = maxHealth;
        currentSpeed = normalSpeed;

        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) playerTarget = p.transform;

        if (healthCanvas != null) originalCanvasScale = healthCanvas.localScale;
    }

    private void Update()
    {
        // 1. NẾU CHẾT THÌ DỪNG TOÀN BỘ LOGIC NGAY LẬP TỨC
        if (isDead) return;

        // 2. XỬ LÝ GIẬT ĐIỆN (Sẽ dừng ngay khi laser không chạm vì shockTimer hết hoặc bị tắt)
        bool isCurrentlyShocked = shockTimer > 0;
        
        if (isCurrentlyShocked)
        {
            shockTimer -= Time.deltaTime; 
            currentSpeed = 0f; 
            if (anim != null) 
            {
                anim.SetBool("isShocked", true);
                anim.SetFloat("Speed", 0f);
            }
            return; // Ưu tiên trạng thái giật điện, không làm gì khác
        }
        else
        {
            currentSpeed = normalSpeed;
            if (anim != null) anim.SetBool("isShocked", false);
        }

        if (playerTarget == null) return;

        FlipSprite();

        float distX = Mathf.Abs(transform.position.x - playerTarget.position.x);
        float distY = Mathf.Abs(transform.position.y - playerTarget.position.y);
        float realDistance = Vector2.Distance(transform.position, playerTarget.position);

        // DI CHUYỂN
        bool isMoving = false;
        if (realDistance > stoppingDistance && currentSpeed > 0)
        {
            transform.position = Vector2.MoveTowards(transform.position, playerTarget.position, currentSpeed * Time.deltaTime);
            isMoving = true;
        }
        
        if (anim != null) anim.SetFloat("Speed", isMoving ? 1f : 0f);
        
        // TẤN CÔNG
        if (Time.time >= nextAttackTime && !isResting)
        {
            if (isRanged)
            {
                if (distX <= stoppingDistance && distY <= yTolerance) Shoot();
            }
            else 
            {
                if (realDistance <= stoppingDistance)
                {
                    MeleeAttack();
                    nextAttackTime = Time.time + attackRate;
                }
            }
        }
    }

    private void MeleeAttack()
    {
        if (anim != null) anim.SetTrigger("Attack");
        PlayerHealth player = playerTarget.GetComponent<PlayerHealth>();
        if (player != null) player.TakeDamage(damageToPlayer);
    }

    private void Shoot()
    {
        if (bulletPrefab != null && firePoint != null)
        {
            if (anim != null) anim.SetTrigger("Attack");
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            currentShots++;
            if (currentShots >= shotsPerBurst) StartRest();
            else nextAttackTime = Time.time + attackRate;
        }
    }

    private void StartRest() { isResting = true; currentShots = 0; Invoke("EndRest", restTime); }
    private void EndRest() { isResting = false; nextAttackTime = Time.time; }

    private void FlipSprite()
    {
        if (transform.position.x > playerTarget.position.x)
            transform.localScale = new Vector3(1, 1, 1);
        else
            transform.localScale = new Vector3(-1, 1, 1);

        if (healthCanvas != null)
        {
            Vector3 fixScale = originalCanvasScale;
            fixScale.x = originalCanvasScale.x * Mathf.Sign(transform.localScale.x);
            healthCanvas.localScale = fixScale;
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;
        currentHealth -= amount;

        if (healthBarFill != null) healthBarFill.fillAmount = currentHealth / maxHealth;
        
        // Kiểm tra máu trước khi chạy GetHit
        if (currentHealth <= 0) 
        {
            Die();
        }
        else if (anim != null && shockTimer <= 0) 
        {
            anim.SetTrigger("GetHit");
        }
    }

    public void ApplyShock(float duration = 0.25f) { shockTimer = duration; }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        // 3. ƯU TIÊN DIE: Tắt ngay trạng thái giật điện để Die chiếm quyền
        if (anim != null) 
        {
            anim.SetBool("isShocked", false); 
            anim.SetTrigger("Die");
        }

        if (GameManager.Instance != null) GameManager.Instance.AddKill();
        
        if (healthPotionPrefab != null && Random.Range(0f, 100f) <= dropChance)
            Instantiate(healthPotionPrefab, transform.position, Quaternion.identity);

        // Vô hiệu hóa va chạm và script
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        if (healthCanvas != null) healthCanvas.gameObject.SetActive(false);
        
        // Dừng Update của script này
        this.enabled = false; 

        // 4. BẮT ĐẦU FADE OUT
        StartCoroutine(FadeOutRoutine());
    }

    private IEnumerator FadeOutRoutine()
    {
        // Vừa để quái diễn Anim ngã xuống (Die), vừa mờ dần
        // Nếu bạn muốn quái nằm im một chút rồi mới mờ, hãy thêm yield return ở đây
        
        float fadeDuration = 1.25f; // Tổng thời gian để biến mất hoàn toàn
        float timer = 0;
        Color startColor = spriteRenderer.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(1.0f, 0f, timer / fadeDuration);
            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null; 
        }

        Destroy(gameObject);
    }
}