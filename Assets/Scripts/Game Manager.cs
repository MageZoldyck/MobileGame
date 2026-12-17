using UnityEngine;
using TMPro;
using System.Collections;
/// <summary>
/// Alec Nguyen
/// 12/16/2026
/// The Game Manager is supposed to handle the backend, such as the combo meter, the hit types
/// and the damage dealt to the enemy. It also handles the UI text (might move to UI Manager later)
/// </summary>
public class GameManager : MonoBehaviour
{
    [SerializeField] private TMP_Text hitTypeText;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private GameObject hitSlash;
    private int Perfect = 0; //gets used later as an added counter
    private int Good = 0; //gets used later as an added counter
    private int Miss = 0; //gets used later as an added counter

    public int comboMeter = 0;
    
    private void Start()
    {
        UpdateHitText();
    }

    //Whenever update his is called, add to the perfect, good, miss, and combo counter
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

        playerController.UpdateComboMultiplier(); //Updates combo multiplier on the player

        if(hitType == HitType.Perfect)
        {
            hitSlash.SetActive(true);
            playerController.DealDamage(2); //double damage on perfect hits
        }
        else if(hitType != HitType.Miss)
        {
            hitSlash.SetActive(true);
            playerController.DealDamage(1); //normal damage on good hits
        }
    
        UpdateHitText();

        StartCoroutine(HitSlash());
    }

    //Updates the hit text on the UI to show the current combo and combo multiplier
    private void UpdateHitText()
    {
        hitTypeText.text = "Combo: " + comboMeter + " | Combo Multiplier: " + playerController.comboMultiplier;
    }

    //Coroutine to hide the hit slash after a short delay
    private IEnumerator HitSlash()
    {
        float smallDelay = 0.1f;

        yield return new WaitForSeconds(smallDelay);

        hitSlash.SetActive(false);
    }
}
