using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Alec Nguyen
/// 12/16/2026
/// Button Manager's role is to create an object pool of buttons and spawn each one at a time
/// </summary>

//Using enum to define the different hit types
public enum HitType
{
    Perfect, Good, Miss
}

public class ButtonManager : MonoBehaviour
{
    //References to other scripts
    [SerializeField] private PlayerController playerController;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private RectTransform buttonSpawnArea;
    [SerializeField] private int poolSize = 3;
    //How long it takes for another button to spawn, currently randomizes from 0.4f to 2f
    [SerializeField] private float minSpawnDelay = 0.4f;
    [SerializeField] private float maxSpawnDelay = 1.5f;
    [SerializeField] private int maxCombo = 30;

    //How long a button should last on the screen
    [SerializeField] private float buttonLifetime = 1f;
    //Starting hittype is a miss
    public HitType hitType = HitType.Miss;

    private List<GameObject> buttonPool = new List<GameObject>();

    //Creates the pool of button prefabs then starts a timer to spawn the buttons
    private void Start()
    {
        CreateButtonPool();
        StartCoroutine(SpawnButtons());
    }

    //Creates a new clone of a button from the button prefab, inside the button spawn area
    private void CreateButtonPool()
    {
        //At the start of the game, create a pool of buttons based on the pool size.
        //For each button, make it a child of the button spawn area,
        //Find the button manager script, deactivate it and add it to the pool.
        for (int i = 0; i < poolSize; i++)
        {
            GameObject newButton = Instantiate(buttonPrefab, buttonSpawnArea);

            Button buttonScript = newButton.GetComponent<Button>();
            buttonScript.FindButtonManager(this);

            newButton.SetActive(false);

            buttonPool.Add(newButton);
        }
    }

    //This function uses a coroutine to spawn buttons based on the combo meter
    private IEnumerator SpawnButtons()
    {
        while (true)
        {
            SpawnButton();

            //Turns the spawn delay into being based on the combo meter, higher combo = faster spawn rate
            float combo = (float)gameManager.comboMeter / maxCombo;
            //Lerp is used to interpolate between the max and min spawn delay based on the combo value
            float spawnDelay = Mathf.Lerp(maxSpawnDelay, minSpawnDelay, combo);

            yield return new WaitForSeconds(spawnDelay);
        }
    }

    //This function spawns a button from the pool
    private void SpawnButton()
    {
        foreach (GameObject button in buttonPool)
        {
            if (!button.activeInHierarchy)
            {
                //For each button in the pool, check if it's inactive. Get the buttonSpawnArea's width and height
                RectTransform buttonRectangle = button.GetComponent<RectTransform>();

                float spawnX = (buttonSpawnArea.rect.width - buttonRectangle.rect.width) / 2f;

                float spawnY = (buttonSpawnArea.rect.height - buttonRectangle.rect.height) / 2f;

                float randomX = Random.Range(-spawnX, spawnX);
                float randomY = Random.Range(-spawnY, spawnY);

                buttonRectangle.anchoredPosition = new Vector2(randomX, randomY);

                //Get the button's component, reset the animation
                Button buttonScript = button.GetComponent<Button>();

                //activate the button and start a coroutine
                button.SetActive(true);

                buttonScript.ButtonReset();

                buttonScript.StartButtonLifetime(buttonLifetime); //using the button's script start lifetime coroutine

                return;
            }
        }
    }

    //This function is called by the button when it is hit, updating the manager the type of hit
    public void RegisterHit(HitType hitType)
    {
        gameManager.UpdateHit(hitType);
    }
}
