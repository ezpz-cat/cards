using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        StartCombat();
    }

    private enum TurnState { Player, Enemy }
    private TurnState currentTurn;

    public void StartCombat()
    {
        // Get the current node's Strata
        Strata currentStrata = GameManager.Instance.currentNode.layer;

        // Spawn enemies that match the current Strata
        EnemyManager.Instance.SpawnEncounter(3, currentStrata);

        currentTurn = TurnState.Player;
        StartCoroutine(PlayerTurn());
    }

    public void CheckCombatEnd()
    {
        // Check if any enemies are still alive
        var enemies = GameObject.FindObjectsOfType<EnemyUI>();
        if (enemies.Length == 0)
        {
            Debug.Log("Combat over — returning to map.");
            StartCoroutine(EndCombat());
        }
    }

    IEnumerator EndCombat()
    {
        // Give gold reward here if needed
        PlayerStats.Instance.gold += 10; // Customize this reward logic

        yield return new WaitForSeconds(1f); // Optional pause for clarity

        // Load the map scene again
        UnityEngine.SceneManagement.SceneManager.LoadScene("MapScene"); // Replace with your actual scene name
    }

    IEnumerator PlayerTurn()
    {
        Debug.Log("Player Turn Begins");
        CardManager.Instance.DrawHand(); // Customize draw amount

        CardInputController.Instance.EnableInput(); // Dragging, etc.

        // Wait for player to end turn manually
        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Space)); // TEMP: Space ends turn

        CardInputController.Instance.DisableInput();

        StartCoroutine(EnemyTurn());
    }

    IEnumerator EnemyTurn()
    {
        Debug.Log("Enemy Turn Begins");
        List<EnemyUI> enemies = new List<EnemyUI>(FindObjectsOfType<EnemyUI>());

        foreach (var enemy in enemies)
        {
            yield return enemy.PerformAction();
            yield return new WaitForSeconds(0.5f); // Small pause between actions
        }

        StartCoroutine(PlayerTurn());
    }
}
