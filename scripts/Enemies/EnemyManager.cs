using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public List<EnemyData> possibleEnemies;
    public List<EnemyUI> SpawnedEnemies { get; private set; } = new List<EnemyUI>();
    public Transform enemyArea;
    public GameObject enemyPrefab;
    public static EnemyManager Instance;

    void Awake()
    {
        Instance = this;
    }

    public void SpawnEncounter(int count, Strata currentStrata)
    {
        SpawnedEnemies.Clear();

        // Filter enemies based on zoneAffinity/strata
        List<EnemyData> validEnemies = possibleEnemies.FindAll(enemy => enemy.zoneAffinity == currentStrata);

        if (validEnemies.Count == 0)
        {
            Debug.LogWarning($"No enemies found for Strata {currentStrata}");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            EnemyData enemyData = validEnemies[Random.Range(0, validEnemies.Count)];
            GameObject enemyObj = Instantiate(enemyPrefab, enemyArea);
            var ui = enemyObj.GetComponent<EnemyUI>();
            ui.Setup(enemyData);
            SpawnedEnemies.Add(ui);
        }
    }

    void Start()
    {
        if (GameManager.Instance != null && GameManager.Instance.currentNode != null)
        {
            Strata currentStrata = GameManager.Instance.currentNode.layer;
            SpawnEncounter(3, currentStrata);
        }
        else
        {
            Debug.LogWarning("Could not determine current node for enemy spawning.");
        }
    }
}
