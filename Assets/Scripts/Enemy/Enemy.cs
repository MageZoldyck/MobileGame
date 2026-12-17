using UnityEngine;
/// <summary>
/// Alec Nguyen
/// 12/16/2026
/// I forgot to use inheritance, I'm making enemies separate from the enemy manager so they take damage separately
/// this will be the parent of NormalEnemy's and BossEnemy's
/// </summary>
public class Enemy : MonoBehaviour
{
    //Using loaded data to update health and coins
    protected float enemyMaxHealth;
    protected float currentEnemyHealth;
    protected int currentEnemyCoins;

    public void InitializeEnemy(EnemyData enemyData)
    {
        enemyMaxHealth = enemyData.enemyMaxHealth;
        currentEnemyHealth = enemyData.enemyMaxHealth;
        currentEnemyCoins = enemyData.enemyCoins;

    }

    public void TakeDamage(float damage)
    {
        currentEnemyHealth -= damage;
        currentEnemyHealth = Mathf.Clamp(currentEnemyHealth, 0, enemyMaxHealth);
    }

    public float GetHealthPercentage()
    {
        return currentEnemyHealth / enemyMaxHealth;
    }

    //Checks if enemy is dead
    public bool IsDead()
    {
        return currentEnemyHealth <= 0;
    }

    //Despite being an empty function, the classes that inherit the script will change what it does
    public virtual void OnDeath()
    {

    }

    public void ResetHealth()
    {
        currentEnemyHealth = enemyMaxHealth;
    }

    public int CoinReward()
    {
        return currentEnemyCoins;
    }
}
