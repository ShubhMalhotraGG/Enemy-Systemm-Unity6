using UnityEngine;

public class Bullet : MonoBehaviour
{

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the bullet hit the player
        if (collision.collider.CompareTag("Player"))
        {
            // Destroy the bullet
            Destroy(gameObject);
        }
    }
}