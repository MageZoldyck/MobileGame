using UnityEngine;
using UnityEngine.UI;
using TMPro;
/// <summary>
/// Alec Nguyen
/// 12/16/2026
/// HUD's role is to Update Health and Coins whenever called
/// </summary>
public class HUD : MonoBehaviour
{
    [SerializeField] private Slider enemyHealthBar;
    [SerializeField] private TMP_Text coinsText;

    void Start()
    {
        UpdateHealthBar(1);
        UpdateCoins(0);
    }
    
    public void UpdateHealthBar(float healthPercent)
    {
        enemyHealthBar.value = healthPercent;
    }

    public void UpdateCoins(int coins)
    {
        coinsText.text = "Coins: " + coins.ToString();
    }
}
