using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Stats")]
    public float moveSpeed = 5f;
    [Range(0.1f, 1f)]
    public float depthMultiplier = 0.7f;

    [Header("Laser Weapon")]
    [Tooltip("Kéo object LaserBeam (con của FirePoint) vào đây")]
    public GameObject laserBeam; 
    
    private Rigidbody2D rb;
    private Vector2 moveDir;
    private bool isFacingRight = true; 

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        if (laserBeam != null) laserBeam.SetActive(false); 
    }

    private void Update()
    {
        ProcessInput();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void ProcessInput()
    {
        if (InputManager.Instance == null) return;

        // Input.GetKey trả về true liên tục khi đè nút -> Dùng để giữ trạng thái Bool
        bool isShooting = Input.GetKey(InputManager.Instance.shoot);

        Transform laserGun = transform.Find("Skin_Gun01");
        bool isHoldingLaser = (laserGun != null && laserGun.gameObject.activeInHierarchy);

        if (isShooting && isHoldingLaser)
        {
            moveDir = Vector2.zero; 
            
            if (laserBeam != null) 
                laserBeam.SetActive(true);
        }
        else
        {
            if (laserBeam != null) 
                laserBeam.SetActive(false);

            float moveX = 0f;
            float moveY = 0f;

            if (Input.GetKey(InputManager.Instance.moveLeft)) moveX = -1f;
            if (Input.GetKey(InputManager.Instance.moveRight)) moveX = 1f;
            if (Input.GetKey(InputManager.Instance.moveUp)) moveY = 1f;
            if (Input.GetKey(InputManager.Instance.moveDown)) moveY = -1f;

            moveDir = new Vector2(moveX, moveY).normalized;

            if (moveX > 0 && !isFacingRight) Flip();
            else if (moveX < 0 && isFacingRight) Flip();
        }

        // TÌM ĐÍCH DANH ANIMATOR CỦA SÚNG ĐANG BẬT
        Animator activeAnim = null;
        foreach (Transform child in transform) 
        {
            if (child.gameObject.activeInHierarchy && child.name.Contains("Skin_Gun"))
            {
                activeAnim = child.GetComponent<Animator>();
                break; 
            }
        }

        // TRUYỀN TÍN HIỆU VÀO ANIMATOR
        if (activeAnim != null)
        {
            // Cập nhật tốc độ di chuyển
            activeAnim.SetFloat("Speed", moveDir.magnitude); 

            // Cập nhật trạng thái bắn (isShooting) cho Bool Parameter trong Animator
            if (isHoldingLaser)
            {
                activeAnim.SetBool("isShooting", isShooting);
            }
            else
            {
                // Nếu không cầm súng laser hoặc không bắn, đảm bảo tắt trạng thái bắn
                activeAnim.SetBool("isShooting", false);
            }
        }
    }

    private void Move()
    {
        Vector2 finalVelocity = moveDir * moveSpeed;
        finalVelocity.y *= depthMultiplier;
        rb.linearVelocity = finalVelocity;
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1f;
        transform.localScale = localScale;
    }
}