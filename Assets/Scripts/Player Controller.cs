using UnityEngine;
using TMPro;

/// <summary>
/// Alec Nguyen
/// 12/16/2026
/// Player Controller is everything that is related to the player, damage dealt, combo mult, coins.
/// </summary>
public class PlayerController : MonoBehaviour
{
    //Stored Variables
    [SerializeField] private EnemyManager enemyManager;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private HUD hud;
    [SerializeField] private TMP_Text damageText;
    [SerializeField] private TMP_Text buttonText;
    [SerializeField] public int playerDamage = 10;
    [SerializeField] public int currentDamage = 0;
    [SerializeField] public int currentCoins = 0;
    public float comboMultiplier;
    private int damageUpgradeCost = 20;
    private int damageUpgradeAmount = 5;

    public void UpdateComboMultiplier()
    {
        // Calculate the combo multiplier based on the combo meter value, ensuring it stays within the range of 1 to 2.5
        //The formula for the Mathf.Max is to ensure the combo multiplier does not add up until 2 successful hits.
        //I did Mathf.Min to ensure the combo stays within a range of 1 to 2.5. This took a lot of googling
        comboMultiplier = Mathf.Min(1f + Mathf.Max(0, gameManager.comboMeter - 1) * 0.1f, 2.5f);
    }

    //Deal damage to enemy based on the player's hit type. 1x for a good and 2x for a perfect
    public void DealDamage(int hitType)
    {
        currentDamage = Mathf.RoundToInt(playerDamage * comboMultiplier * hitType);

        enemyManager.DamageEnemy(currentDamage);
    }

    //On upgrade damage, the current coins will be deleted based on the price of the upgrade
    //The cost of the next upgrade will increase, and the players damage will be increased
    public void UpgradeDamage()
    {
        if (currentCoins >= damageUpgradeCost)
        {
            currentCoins -= damageUpgradeCost;
            playerDamage += damageUpgradeAmount;
            damageUpgradeCost += 10;

            int futureDamage = playerDamage + damageUpgradeAmount;

            damageText.text = playerDamage.ToString() + " -> " + futureDamage.ToString();
            buttonText.text = "Upgrade - " + damageUpgradeCost.ToString() + " Coins";

            hud.UpdateCoins(currentCoins);
        }
    }
}
