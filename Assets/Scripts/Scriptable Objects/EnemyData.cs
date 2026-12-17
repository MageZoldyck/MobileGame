using UnityEngine;
/// <summary>
/// Alec Nguyen
/// 12/16/2026
/// This is a scriptable objects that will allow me to store a bunch of enemies
/// their name, health, coins, and what prefab to connect them to
/// </summary>
[CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public float enemyMaxHealth;
    public int enemyCoins;
    public GameObject enemyPrefab;
}
