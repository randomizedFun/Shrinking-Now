using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelect : MonoBehaviour
{
    [Header("Level Buttons (drag Level1, Level2, … in order)")]
    public UnityEngine.UI.Button[] levelButtons;

    private void Start()
    {
        // Default: only Level 1 is unlocked
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        for (int i = 0; i < levelButtons.Length; i++)
        {
            int buildIndex = i + 1; // MainMenu = 0, Level1 = 1, Level2 = 2, etc.

            // Lock or unlock button
            levelButtons[i].interactable = (buildIndex <= unlockedLevel);

            // Fix closure bug (make sure each button loads the right scene)
            int capturedIndex = buildIndex;
            levelButtons[i].onClick.RemoveAllListeners();
            levelButtons[i].onClick.AddListener(() => SceneManager.LoadScene(capturedIndex));
        }
    }
}
