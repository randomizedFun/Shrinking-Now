using UnityEngine;

public class Button : MonoBehaviour
{
    public GameObject Lever; // Reference to the door GameObject
    [SerializeField] private float moveDistance; // Distance to move the door
    private bool shouldMoveLeft = false; // Flag to control constant movement
    private void Update()
    {
        if (shouldMoveLeft == true)
        {
            Lever.transform.Translate(Vector2.left * moveDistance * Time.deltaTime);
        }
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player")) // Check if the button object is colliding with the player
        {
            shouldMoveLeft = true; // Start moving the door to the left
            this.gameObject.transform.position = new Vector2(100, 100);
        }
    }
}
