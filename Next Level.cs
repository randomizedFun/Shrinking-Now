using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevel : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            int currentIndex = SceneManager.GetActiveScene().buildIndex;
            int nextIndex = currentIndex + 1;

            // Unlock next level
            int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);
            if (nextIndex > unlockedLevel)
            {
                PlayerPrefs.SetInt("UnlockedLevel", nextIndex);
                PlayerPrefs.Save();
            }

            // Save last played
            PlayerPrefs.SetInt("LastLevel", nextIndex);
            PlayerPrefs.Save();

            // Load next scene
            SceneManager.LoadScene(nextIndex);
        }
    }
}
