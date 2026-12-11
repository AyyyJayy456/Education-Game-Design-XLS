using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameplaySceneName = "Movement&Shooting";

    public void PlayGame()
    {
        // Loads the gameplay scene
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
    }

    public void LoadLevel(int levelIndex)
    {
        string level;
        switch (levelIndex)
        {
            case 0:
                level = "Tutorial";
                break;
            case 1:
                level = "Level_1";
                break;
            case 2:
                level = "Level_2";
                break;
            case 3:
                level = "Level_3";
                break;
            case 4:
                level = "Level_4";
                break;
            default:
                Debug.LogError("Invalid level index: " + levelIndex);
                return;
        }
        SceneManager.LoadSceneAsync(level);
    }
}