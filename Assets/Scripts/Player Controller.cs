using UnityEngine;

public class PlayerController : MonoBehaviour
{

    [SerializeField] private EnemyManager enemyManager;
    [SerializeField] private GameManager gameManager;
    [SerializeField] public int playerDamage = 10;
    [SerializeField] public int currentDamage = 0;
    [SerializeField] public int currentCoins = 0;
    public float comboMultiplier = 1f;

    public void UpdateComboMultiplier()
    {
        comboMultiplier = Mathf.Min(1f + (gameManager.comboMeter * 0.1f), 2.5f);
    }

    public void DealDamage(int hitType)
    {
        currentDamage = Mathf.RoundToInt(playerDamage * comboMultiplier * hitType);

        enemyManager.DamageEnemy(currentDamage);
    }
}
