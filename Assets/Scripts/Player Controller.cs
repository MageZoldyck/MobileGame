using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] public int playerDamage = 10;
    [SerializeField] public int currentDamage = 0;    
    [SerializeField] public EnemyManager enemyManager;
    [SerializeField] private GameManager gameManager;
    public float comboMultiplier = 1f;

    public void UpdateComboMultiplier()
    {
        comboMultiplier = Mathf.Min(1f + (gameManager.comboMeter * 0.1f), 2.5f);
    }

    public void DealDamage()
    {
        currentDamage = Mathf.RoundToInt(playerDamage * comboMultiplier);

        enemyManager.DamageEnemy(currentDamage);
    }
}
