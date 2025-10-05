using UnityEngine;

public class Pad : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D other)
    {
        // Check if the collided object has the "Player" tag
        if (other.gameObject.CompareTag("Player"))
        {
            // Get the Rigidbody2D component from the collided object
            Rigidbody2D playerRb = other.gameObject.GetComponent<Rigidbody2D>();

            // Ensure the Rigidbody2D component exists before trying to access it
            if (playerRb != null)
            {
                // Reverse the gravity scale
                playerRb.gravityScale *= -1;
            }
        }
    }
}
