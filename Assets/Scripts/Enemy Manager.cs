using UnityEngine;

public enum ZoneType
{
    Beginner, Intermediate, Hard, Boss
}

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private Enemy currentEnemy;
    [SerializeField] private HUD hud;
    [SerializeField] public float enemyMaxHealth = 500f;
    public float currentEnemyHealth;
    public int currentEnemyCoins = 10;

    private void Awake()
    {
        currentEnemyHealth = enemyMaxHealth;
    }

    public void DamageEnemy(float damage)
    {
        currentEnemyHealth -= damage;
        currentEnemyHealth = Mathf.Clamp(currentEnemyHealth, 0, enemyMaxHealth);

        hud.UpdateHealthBar(currentEnemyHealth / enemyMaxHealth);

        if (currentEnemyHealth == 0)
        {
            print("Player killed current enemy");
            OnEnemyDeath();
        }
    }
    /*
    public void UpdateEnemyMaxHealth()
    {

    }
    */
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
