using UnityEngine;
/// <summary>
/// Alec Nguyen
/// 12/16/2026
/// The normal enemies will only reset on death
/// </summary>
public class NormalEnemy : Enemy
{
    public override void OnDeath()
    {
        ResetHealth();
    }
}
