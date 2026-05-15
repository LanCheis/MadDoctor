using UnityEngine;
public class HealthPotion : MonoBehaviour {
    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            other.GetComponent<PlayerHealth>().Heal(0.25f); // Hồi 25%
            Destroy(gameObject);
        }
    }
}