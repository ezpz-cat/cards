using System.Collections.Generic;
using UnityEngine;

public class CardManager : MonoBehaviour
{
    public List<CardData> startingDeck;

    private List<CardData> drawPile = new List<CardData>();
    private List<CardData> hand = new List<CardData>();
    private List<CardData> discardPile = new List<CardData>();

    public static CardManager Instance;
    public Transform handArea;
    public GameObject cardPrefab;

    public int maxHandSize = 5;

    void Start()
    {
        Instance = this;
        InitializeDeck();
        DrawHand();
    }

    void InitializeDeck()
    {
        drawPile = new List<CardData>(startingDeck);
        Shuffle(drawPile);
    }

    public void DrawReplacementCard()
    {
        if (drawPile.Count == 0)
            ReshuffleDiscardIntoDraw();

        if (drawPile.Count == 0)
            return;

        CardData drawn = drawPile[0];
        drawPile.RemoveAt(0);
        hand.Add(drawn);

        GameObject cardObj = Instantiate(cardPrefab, handArea);
        cardObj.GetComponent<CardUI>().Setup(drawn);
        cardObj.GetComponent<CardDraggable>().cardData = drawn; // ✅ Assign card data here
    }

    public void DrawHand()
    {
        ClearHand();

        for (int i = 0; i < maxHandSize; i++)
        {
            if (drawPile.Count == 0)
                ReshuffleDiscardIntoDraw();

            if (drawPile.Count == 0)
                break; // Still empty? Nothing to draw.

            CardData drawn = drawPile[0];
            drawPile.RemoveAt(0);
            hand.Add(drawn);

            GameObject cardObj = Instantiate(cardPrefab, handArea);
            cardObj.GetComponent<CardUI>().Setup(drawn);
            cardObj.GetComponent<CardDraggable>().cardData = drawn; // ✅ Assign card data here

        }
    }

    void ClearHand()
    {
        foreach (Transform card in handArea)
        {
            Destroy(card.gameObject);
        }

        hand.Clear();
    }

    void ReshuffleDiscardIntoDraw()
    {
        drawPile.AddRange(discardPile);
        discardPile.Clear();
        Shuffle(drawPile);
    }

    void Shuffle(List<CardData> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            CardData temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    public void Discard(CardData card)
    {
        discardPile.Add(card);
        hand.Remove(card);
    }
}
