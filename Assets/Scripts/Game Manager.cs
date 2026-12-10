using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TMP_Text hitTypeText;
    [SerializeField] private PlayerController playerController;
    private int Perfect = 0;
    private int Good = 0;
    private int Miss = 0;

    public int comboMeter = 0;
    
    private void Start()
    {
        UpdateHitText();
    }

    public void UpdateHit(HitType hitType)
    {
        switch(hitType)
        {
            case HitType.Perfect:
                Perfect++;
                comboMeter++;
                break;
            case HitType.Good:
                Good++;
                comboMeter++;
                break;
            case HitType.Miss:
                Miss++;
                comboMeter = 0; //fully resets combo on a miss
                break;
        }

        playerController.UpdateComboMultiplier();

        if(hitType != HitType.Miss)
        {
            playerController.DealDamage();
        }

        UpdateHitText();
    }

    private void UpdateHitText()
    {
        hitTypeText.text = "Combo: " + comboMeter + " | Combo Multiplier: " + playerController.comboMultiplier;
    }
}
