using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] public int playerDamage = 10;
    [SerializeField] public EnemyManager enemyManager;

    public void ScreenTouched(InputAction.CallbackContext context)
    {
        if (context.performed)
            DealDamage();
    }

    public void DealDamage()
    {
        enemyManager.DamageEnemy(playerDamage);
    }
}
