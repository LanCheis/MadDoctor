using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Target")]
    public Transform player;
    
    [Header("Camera Feel")]
    public float smoothTime = 0.25f; // Thời gian trễ (số càng to camera đi càng lướt)
    private Vector3 velocity = Vector3.zero;
    public Vector3 offset = new Vector3(0f, 0f, -10f); // Camera 2D luôn phải lùi lại ở trục Z

    [Header("Map Boundaries")]
    [Tooltip("Tọa độ X, Y góc dưới cùng bên trái của map")]
    public Vector2 minBounds; 
    [Tooltip("Tọa độ X, Y góc trên cùng bên phải của map")]
    public Vector2 maxBounds;

    private void LateUpdate() 
    {
        // Dùng LateUpdate để Camera luôn di chuyển SAU KHI Player đã di chuyển xong, giúp tránh giật lag
        if (player == null) return;

        // Vị trí Camera muốn đi tới
        Vector3 targetPos = player.position + offset;

        // BÓP KHUNG: Chặn không cho tọa độ Camera vượt qua mức min và max
        targetPos.x = Mathf.Clamp(targetPos.x, minBounds.x, maxBounds.x);
        targetPos.y = Mathf.Clamp(targetPos.y, minBounds.y, maxBounds.y);

        // Di chuyển cực mượt tới điểm đã bị bóp khung
        transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref velocity, smoothTime);
    }
}