using UnityEngine;

public class CardInputController : MonoBehaviour
{
    public static CardInputController Instance;

    public bool inputEnabled = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    /// <summary>
    /// Called by TurnManager when it's the player's turn.
    /// </summary>
    public void EnableInput()
    {
        inputEnabled = true;
    }

    /// <summary>
    /// Called by TurnManager when input should stop.
    /// </summary>
    public void DisableInput()
    {
        inputEnabled = false;
    }

    /// <summary>
    /// Used by cards to check if interaction is allowed.
    /// </summary>
    public bool CanPlayCard()
    {
        return inputEnabled;
    }
}
