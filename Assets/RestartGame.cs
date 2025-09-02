using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    // Function to restart the game
    public void RestartGame()
    {
        SceneManager.LoadScene("_Scene_0"); // Replace "GameScene" with the name of your game scene
    }

    // Function to quit the game
    public void QuitGame()
    {
        SceneManager.LoadScene("StartScreen"); // Replace "GameScene" with the name of your Starting game scene
    }
}
