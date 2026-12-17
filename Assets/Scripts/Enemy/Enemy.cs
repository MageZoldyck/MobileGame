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

    //start the enemy and assign scripts variables with data's variables
    public void InitializeEnemy(EnemyData enemyData)
    {
        enemyMaxHealth = enemyData.enemyMaxHealth;
        currentEnemyHealth = enemyData.enemyMaxHealth;
        currentEnemyCoins = enemyData.enemyCoins;
    }

    //When damage is taken, remove health from the enemy
    public void TakeDamage(float damage)
    {
        currentEnemyHealth -= damage;
        currentEnemyHealth = Mathf.Clamp(currentEnemyHealth, 0, enemyMaxHealth);
    }

    //When called gets the health percentage to update the UI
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

    //When called change the current enemies health to the max health
    public void ResetHealth()
    {
        currentEnemyHealth = enemyMaxHealth;
    }

    //When called gives out the current enemies coins
    public int CoinReward()
    {
        return currentEnemyCoins;
    }
}
