using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUD : MonoBehaviour
{
    [SerializeField] private Slider enemyHealthBar;

    void Start()
    {
        UpdateHealthBar(1);
    }
    
    public void UpdateHealthBar(float healthPercent)
    {
        enemyHealthBar.value = healthPercent;
    }
}
