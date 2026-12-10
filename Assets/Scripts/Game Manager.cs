using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TMP_Text hitTypeText;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private GameObject hitSlash;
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

        if(hitType == HitType.Perfect)
        {
            hitSlash.SetActive(true);
            playerController.DealDamage(2);
        }
        else if(hitType != HitType.Miss)
        {
            hitSlash.SetActive(true);
            playerController.DealDamage(1);
        }
    
        UpdateHitText();

        StartCoroutine(HitSlash());
    }

    private void UpdateHitText()
    {
        hitTypeText.text = "Combo: " + comboMeter + " | Combo Multiplier: " + playerController.comboMultiplier;
    }

    private IEnumerator HitSlash()
    {
        float smallDelay = 0.1f;

        yield return new WaitForSeconds(smallDelay);

        hitSlash.SetActive(false);
    }
}
