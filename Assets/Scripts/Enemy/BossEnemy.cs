using UnityEngine;
/// <summary>
/// Alec Nguyen
/// 12/16/2026
/// Boss Enemy inherits from the base Enemy script, giving special conditions for when the player versus a boss
/// </summary>
public class BossEnemy : Enemy
{
    //time limit for fighting the boss
    [SerializeField] private float timeLimit = 60f;
    private UIManager uiManager; //stored reference to update UI
    private float timeLeft; //Time left updates as a lose condition
    private bool bossFightActive = false; //Activates boss fight as a bool
    //Starts boss fights sets the boss fight active and adjust the time
    public void StartBossFight()
    {
        timeLeft = timeLimit;
        bossFightActive = true;

        uiManager.UpdateBossTimer(timeLeft);
    }    
    //End boss fight resets the time and sets boss fight to inactive
    public void EndBossFight()
    {
        bossFightActive = false;
        Time.timeScale = 0; //pauses timer to see how much remains
        timeLeft = timeLimit; //resets boss timer
    }
    //Initialize boss gets called by the ui manager to assign it's manager to this script when the boss spawns in
    public void InitializeBoss(UIManager manager)
    {
        uiManager = manager;
    }

    //On death is the boss's death, shows victory screen and ends the boss fight to pause the time
    public override void OnDeath()
    {
        uiManager.ShowVictory();
        EndBossFight();
    }

    //Updates the time left on the boss
    private void Update()
    {
        if(bossFightActive)
        {
            timeLeft -= Time.deltaTime;
            timeLeft = Mathf.Max(timeLeft, 0f);

            uiManager.UpdateBossTimer(timeLeft);

            //defeat conditions, when time reaches 0 end the boss fight
            if(timeLeft <= 0)
            {
                timeLeft = 0;

                uiManager.ShowDefeat();
                EndBossFight();
            }
        }
    }
}
