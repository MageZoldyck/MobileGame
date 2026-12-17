using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Alec Nguyen
/// 12/16/2026
/// UI Manager's role is to manage the UI elements in the game, opening and closing panels
/// handling the time scale when panels are open or closed.
/// </summary>
public class UIManager : MonoBehaviour
{
    //Stored References
    [SerializeField] private GameObject upgradesPanel;
    [SerializeField] private GameObject zonesPanel;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject defeatPanel;
    [SerializeField] private EnemyManager enemyManager;
    [SerializeField] private TMP_Text bossTimerText;
    //Home button returns to main menu scene
    public void HomeButton()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
    public void ShowVictory() //Show panel pause time
    {
        Time.timeScale = 0;
        victoryPanel.SetActive(true);
    }
    //All 3 are to show, hide, and exit the defeat panel
    public void ShowDefeat()
    {
        Time.timeScale = 0;
        defeatPanel.SetActive(true);
    }
    //All 2 are to show and exit the upgrades panel
    public void OpenUpgradesButton()
    {
        upgradesPanel.SetActive(true);
        Time.timeScale = 0;
    }
    public void CloseUpgradesButton()
    {
        upgradesPanel.SetActive(false);
        Time.timeScale = 1;
    }
    //All 2 are to show and exit the zones panel
    public void OpenZonesButton()
    {
        zonesPanel.SetActive(true);
        Time.timeScale = 0;
    }
    public void CloseZonesButton()
    {
        zonesPanel.SetActive(false);
        Time.timeScale = 1;
    }
    //All 3 are to show, hide, the time text while also updating the time on the boss
    public void ShowBossTimer()
    {
        bossTimerText.gameObject.SetActive(true);
    }
    public void HideBossTimer()
    {
        bossTimerText.gameObject.SetActive(false);
    }
    //Calls to update the boss timer's number
    public void UpdateBossTimer(float timeLeft)
    {
        bossTimerText.text = "Time Remaining: " + Mathf.CeilToInt(timeLeft).ToString(); //CeilToInt is used to not show 0 when before it's 0
    }
    public void Retry() //Retry boss, show time again
    {
        victoryPanel.SetActive(false);
        defeatPanel.SetActive(false);
        Time.timeScale = 1;

        enemyManager.ResetEnemy();
    }
    public void Quit() //Quit Game
    {
        Application.Quit();
    }
}
