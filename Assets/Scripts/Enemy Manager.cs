using UnityEngine;
/// <summary>
/// Alec Nguyen
/// 12/16/2026
/// Enemy Manager's role is to make sure the enemy's health, coins, and zone type are properly loaded and updated
/// </summary>
public enum ZoneType
{
    Beginner, Intermediate, Boss
}

public class EnemyManager : MonoBehaviour
{
    //Stored references
    [SerializeField] private PlayerController playerController;
    [SerializeField] private HUD hud;
    [SerializeField] private Transform enemySpawnPoint;
    [SerializeField] private UIManager uiManager;
    public ZoneType zoneType;
    //Stores the other enemies data
    [SerializeField] private EnemyData beginnerEnemy;
    [SerializeField] private EnemyData intermediateEnemy;
    [SerializeField] private EnemyData bossEnemy;
    private EnemyData currentEnemyData;
    private GameObject currentEnemy; //gets used later when I instantiate the prefab
    private Enemy enemy;


    private void Awake()
    {
        zoneType = ZoneType.Beginner;
        UpdateZone();
    }

    //Load enemy data from the a Scriptable Object containing, name, health, coins and prefab of the enemy
    public void LoadEnemyData(EnemyData enemyData)
    {
        currentEnemyData = enemyData;

        SpawnEnemyData();

        hud.UpdateHealthBar(enemy.GetHealthPercentage());
    }

    //Uses the loaded enemy data to spawn the enemy prefab at a preferred spawn point with 0 rotation
    public void SpawnEnemyData()
    {
        //makes sure multiple enemies aren't on the screen at once
        if (currentEnemy != null)
        {
            Destroy(currentEnemy);
        }

        currentEnemy = Instantiate(currentEnemyData.enemyPrefab, enemySpawnPoint.position, Quaternion.identity);

        enemy = currentEnemy.GetComponent<Enemy>();
        enemy.InitializeEnemy(currentEnemyData);

        BossEnemy boss = currentEnemy.GetComponent<BossEnemy>();

        if(boss != null)
        {
            boss.InitializeBoss(uiManager);
            boss.StartBossFight();
        }
    }

    //UpdateZone uses a switch statement to change the zone's enemy depending on the zonetype active
    public void UpdateZone()
    {
        switch (zoneType)
        {
            case ZoneType.Beginner:
                LoadEnemyData(beginnerEnemy);
                uiManager.HideBossTimer();
                break;
            case ZoneType.Intermediate:

                LoadEnemyData(intermediateEnemy);
                uiManager.HideBossTimer();
                break;
            case ZoneType.Boss:
                LoadEnemyData(bossEnemy);
                uiManager.ShowBossTimer();
                break;
            default:
                break;
        }
    }
    
    //All 3 are given to buttons to update the zone type.
    public void ChangeZoneBeginner()
    {
        zoneType = ZoneType.Beginner;
        UpdateZone();
    }
    public void ChangeZoneIntermediate()
    {

        zoneType = ZoneType.Intermediate;
        UpdateZone();
    }
    public void ChangeZoneBoss()
    {

        zoneType = ZoneType.Boss;
        UpdateZone();
    }

    //Updates the enemy's health based on the damage dealt by the player
    public void DamageEnemy(float damage)
    {
        //Prevents damaging a dead enemy so they don't repeatedly get coins
        if(enemy.IsDead())
        {
            return;
        }

        enemy.TakeDamage(damage);

        if (enemy.IsDead()) //if enemy is dead call death condition
        {
            OnEnemyDeath(); 
        }
        else //otherwise update their health bar
        {
            hud.UpdateHealthBar(enemy.GetHealthPercentage());
        }
    }

    //When the enemy dies, add coins to player, reset the enemy
    public void OnEnemyDeath()
    {
        playerController.currentCoins += enemy.CoinReward();

        hud.UpdateCoins(playerController.currentCoins);

        enemy.OnDeath();

        hud.UpdateHealthBar(enemy.GetHealthPercentage());
    }

    //Reset enemy resets the health and updates the UI
    public void ResetEnemy()
    {
        enemy.ResetHealth();

        hud.UpdateHealthBar(enemy.GetHealthPercentage());

        //If the enemy reset is a boss, reset the bossfight
        BossEnemy boss = currentEnemy.GetComponent<BossEnemy>();

        if (boss != null)
        {
            boss.StartBossFight();
        }
    }
}
