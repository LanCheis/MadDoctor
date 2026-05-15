using UnityEngine;
using UnityEngine.UI;

public class WeaponManager : MonoBehaviour
{
    public enum WeaponState
    {
        Gun01_BasicAndElectric,
        Gun02_Heavy,
        Gun03_Rapid,
        Gun04_Manual
    }

    [Header("Weapon Configuration")]
    public WeaponState currentWeaponState;
    public GameObject[] weaponSkins; // Các khẩu súng gắn trên tay nhân vật

    [Header("UI Configuration")]
    public Image weaponUIIcon; 
    public Sprite[] weaponUISprites; 

    [Header("Animation")]
    public Animator playerAnimator; // MỚI: Biến để chạy Animation đổi súng

    private void Start()
    {
        UpdateWeaponVisuals();
    }

    private void Update()
    {
        // ĐỔI SÚNG BẰNG PHÍM Q (hoặc phím cấu hình trong InputManager)
        if (InputManager.Instance != null && Input.GetKeyDown(InputManager.Instance.swapWeapon))
        {
            CycleNextWeapon();
        }

        // ĐỔI SÚNG BẰNG PHÍM SỐ
        if (Input.GetKeyDown(KeyCode.Alpha1)) SwitchToWeapon(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SwitchToWeapon(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SwitchToWeapon(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) SwitchToWeapon(3);
    }

    // Hàm mới xử lý chung cho cả phím Q và phím số
    private void SwitchToWeapon(int weaponIndex)
    {
        // Chặn lỗi nếu bấm số lớn hơn số lượng súng bạn đang có
        if (weaponIndex >= weaponSkins.Length) return;

        // Nếu bấm đúng số của súng đang cầm thì không làm gì cả (đỡ bị lặp animation)
        if ((int)currentWeaponState == weaponIndex) return;

        currentWeaponState = (WeaponState)weaponIndex;

        // CHẠY ANIMATION
        if (playerAnimator != null)
        {
            // Tên Trigger này phải GIỐNG HỆT tên bạn đặt trong tab Animator của Unity
            playerAnimator.SetTrigger("Swap"); 
        }

        UpdateWeaponVisuals();
    }

    private void CycleNextWeapon()
    {
        // Đổi index súng tiếp theo (xoay vòng)
        int nextWeaponIndex = ((int)currentWeaponState + 1) % weaponSkins.Length;
        SwitchToWeapon(nextWeaponIndex);
    }

    private void UpdateWeaponVisuals()
    {
        // 1. TẮT TẤT CẢ SÚNG
        for (int i = 0; i < weaponSkins.Length; i++)
        {
            if (weaponSkins[i] != null) 
            {
                weaponSkins[i].SetActive(false);
            }
        }

        // 2. BẬT ĐÚNG CÂY SÚNG ĐANG CHỌN
        int activeIndex = (int)currentWeaponState;
        if (activeIndex < weaponSkins.Length && weaponSkins[activeIndex] != null)
        {
            weaponSkins[activeIndex].SetActive(true);
        }

        // 3. CẬP NHẬT ICON UI
        if (weaponUIIcon != null && activeIndex < weaponUISprites.Length)
        {
            weaponUIIcon.sprite = weaponUISprites[activeIndex];
        }
    }
}