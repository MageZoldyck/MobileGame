using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] public float enemyMaxHealth = 100f;
    public float currentEnemyHealth;
    private HUD hud;

    private void Awake()
    {
        currentEnemyHealth = enemyMaxHealth;

        hud = FindAnyObjectByType<HUD>();
    }

    public void DamageEnemy(float damage)
    {
        currentEnemyHealth -= damage;
        currentEnemyHealth = Mathf.Clamp(currentEnemyHealth, 0, enemyMaxHealth);

        hud.UpdateHealthBar(currentEnemyHealth / enemyMaxHealth);

        if (currentEnemyHealth == 0)
        {
            print("Player killed current enemy");
        }
    }
}
