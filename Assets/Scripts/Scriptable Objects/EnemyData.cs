using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public float enemyMaxHealth;
    public int enemyCoins;
    public GameObject enemyPrefab;
}
