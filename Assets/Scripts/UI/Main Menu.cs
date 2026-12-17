using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Alec Nguyen
/// 12/16/2026
/// Main Menu's role is to handle the main menu buttons which is just play and quit
/// </summary>
public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
