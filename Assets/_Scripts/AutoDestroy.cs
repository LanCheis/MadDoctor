using UnityEngine;
public class AutoDestroy : MonoBehaviour {
    public float delay = 0.5f; // Chỉnh bằng thời gian chạy hết animation khói
    void Start() { Destroy(gameObject, delay); }
}