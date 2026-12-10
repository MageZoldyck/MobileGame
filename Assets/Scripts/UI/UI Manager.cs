using UnityEngine;
using UnityEngine.SceneManagement;


public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject upgradesPanel;
    [SerializeField] private GameObject zonesPanel;
    public void HomeButton()
    {
        SceneManager.LoadScene(0);
    }
    /*
    public void BossButton()
    {

    }
    public void VictoryScreen()
    {

    }
    public void DefeatScreen()
    {

    }
    */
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
}
