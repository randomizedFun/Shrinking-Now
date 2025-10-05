using UnityEngine;

public class Enemy : MonoBehaviour
{
    public GameObject player;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            player.gameObject.SetActive(false);
        }
    }
}
