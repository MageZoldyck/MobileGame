using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Alec Nguyen
/// 12/3/2026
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
    [SerializeField] private int poolSize = 5;
    //How long it takes for another button to spawn, currently randomizes from 0.8f to 2f
    [SerializeField] private float minSpawnDelay = 0.8f;
    [SerializeField] private float maxSpawnDelay = 2f;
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
        for (int i = 0; i < poolSize; i++)
        {
            GameObject newButton = Instantiate(buttonPrefab, buttonSpawnArea);

            Button buttonScript = newButton.GetComponent<Button>();
            buttonScript.FindButtonManager(this);

            newButton.SetActive(false);

            buttonPool.Add(newButton);
        }
    }

    private IEnumerator SpawnButtons()
    {
        while (true)
        {
            SpawnButton();

            float randomInterval = Random.Range(minSpawnDelay, maxSpawnDelay);

            yield return new WaitForSeconds(randomInterval);
        }
    }

    private IEnumerator ReturnAfterDelay(GameObject button)
    {
        yield return new WaitForSeconds(buttonLifetime);

        if (button != null)
        {
            Button buttonScript = button.GetComponent<Button>();

            buttonScript.OnExpiration();

            button.SetActive(false);
        }
    }

    private void SpawnButton()
    {
        foreach (GameObject button in buttonPool)
        {
            if (!button.activeInHierarchy)
            {
                RectTransform buttonRectangle = button.GetComponent<RectTransform>();

                float spawnX = (buttonSpawnArea.rect.width - buttonRectangle.rect.width) / 2f;

                float spawnY = (buttonSpawnArea.rect.height - buttonRectangle.rect.height) / 2f;

                float randomX = Random.Range(-spawnX, spawnX);
                float randomY = Random.Range(-spawnY, spawnY);

                buttonRectangle.anchoredPosition = new Vector2(randomX, randomY);

                Button buttonScript = button.GetComponent<Button>();

                buttonScript.ButtonReset();

                button.SetActive(true);

                StartCoroutine(ReturnAfterDelay(button));

                return;
            }
        }
    }

    public void RegisterHit(HitType hitType)
    {
        gameManager.UpdateHit(hitType);
    }
}
