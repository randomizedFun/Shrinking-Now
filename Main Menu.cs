using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("UI References")]
    public GameObject levelSelectMenu;
    public GameObject startButton;
    public GameObject quitButton;
    public GameObject backButton;
    public GameObject yesQuit;
    public GameObject noQuit;
    public GameObject Retry;
    public GameObject HowToPlay;
    public GameObject player;

    private void Update()
    {
        if(!player.activeSelf)
        {
            Retry.SetActive(true);
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        if (Input.GetKeyDown(KeyCode.H) && HowToPlay.activeSelf)
        {
            HowToPlay.SetActive(false);
        }
        else if (Input.GetKeyDown(KeyCode.H) && !HowToPlay.activeSelf)
        {
            HowToPlay.SetActive(true);
        }
        if (Input.GetKeyDown(KeyCode.P))
        {
            SceneManager.LoadScene(6);
        }
    }

    // -------------------------------
    // Quit game (only works in build)
    // -------------------------------

    public void ShowQuitConfirmation()
    {
        yesQuit.SetActive(true);
        noQuit.SetActive(true);
        startButton.SetActive(false);
        quitButton.SetActive(false);
    }
    public void HideQuitConfirmation()
    {
        yesQuit.SetActive(false);
        noQuit.SetActive(false);
        startButton.SetActive(true);
        quitButton.SetActive(true);
    }
    public void Quit()
    {
        Application.Quit();
    }

    // -------------------------------
    // Show the level select menu
    // -------------------------------
    public void StartGame()
    {
        levelSelectMenu.SetActive(true);
        backButton.SetActive(true);

        startButton.SetActive(false);
        quitButton.SetActive(false);
    }

    // -------------------------------
    // Hide level select, return to main
    // -------------------------------
    public void BackToMainMenu()
    {
        levelSelectMenu.SetActive(false);
        backButton.SetActive(false);

        startButton.SetActive(true);
        quitButton.SetActive(true);
    }

    // -------------------------------
    // Return to main menu scene (index 0)
    // -------------------------------
    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene(0);
    }
}
