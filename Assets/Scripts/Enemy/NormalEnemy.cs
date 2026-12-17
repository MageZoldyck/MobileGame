using UnityEngine;

public class NormalEnemy : Enemy
{
    public override void OnDeath()
    {
        ResetHealth();
    }
}
