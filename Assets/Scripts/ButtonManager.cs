using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ButtonManager : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private RectTransform buttonSpawnArea;
    [SerializeField] private int poolSize = 5;
    [SerializeField] private float minSpawnDelay = 0.8f;
    [SerializeField] private float maxSpawnDelay = 2f;
    [SerializeField] private float distanceBetweenButtons = 180f;
    [SerializeField] private float buttonLifetime = 1f;

    private List<GameObject> buttonPool = new List<GameObject>();

    private void Start()
    {
        CreateButtonPool();
        StartCoroutine(SpawnButtons());
    }

    private void CreateButtonPool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject newButton = Instantiate(buttonPrefab, buttonSpawnArea);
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

                button.SetActive(true);

                StartCoroutine(ReturnAfterDelay(button));

                return;
            }
        }
    }

    public void RegisterHit(bool isPerfect)
    {
        if (isPerfect)
        {
            print("Perfect Hit!");
            playerController.DealDamage();
        }
        else
        {
            print("Hit!");
            playerController.DealDamage();
        }
    }
}
