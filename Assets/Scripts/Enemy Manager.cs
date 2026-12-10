using UnityEngine;

public enum ZoneType
{
    Beginner, Intermediate, Hard, Boss
}

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private HUD hud;
    [SerializeField] public float enemyMaxHealth = 500f;
    public float currentEnemyHealth;
    public int currentEnemyCoins = 10;
    public ZoneType zoneType;

    private void Awake()
    {
        currentEnemyHealth = enemyMaxHealth;
    }
    public void UpdateZone(ZoneType zone)
    {
        switch (zone)
        {
            case ZoneType.Beginner:
                enemyMaxHealth = 500;
                currentEnemyCoins = 10;
                break;
            case ZoneType.Intermediate:
                enemyMaxHealth = 1000;
                currentEnemyCoins = 20;
                break;
            case ZoneType.Hard:
                enemyMaxHealth = 2000;
                currentEnemyCoins = 30;
                break;
            case ZoneType.Boss:
                enemyMaxHealth = 10000;
                break;
            default:
                break;
        }
    }
    public void DamageEnemy(float damage)
    {
        currentEnemyHealth -= damage;
        currentEnemyHealth = Mathf.Clamp(currentEnemyHealth, 0, enemyMaxHealth);

        hud.UpdateHealthBar(currentEnemyHealth / enemyMaxHealth);

        if (currentEnemyHealth == 0)
        {
            OnEnemyDeath();
        }
    }
    public void OnEnemyDeath()
    {
        playerController.currentCoins += currentEnemyCoins;

        hud.UpdateCoins(playerController.currentCoins);
        
        ResetEnemy();
    }
    public void ResetEnemy()
    {
        currentEnemyHealth = enemyMaxHealth;

        hud.UpdateHealthBar(currentEnemyHealth / enemyMaxHealth);
    }
}
