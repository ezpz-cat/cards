using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class CardSpawner : MonoBehaviour
{
    public List<CardData> cardsToSpawn;
    public GameObject cardPrefab;

    void Start()
    {
        foreach (var cardData in cardsToSpawn)
        {
            GameObject cardObj = Instantiate(cardPrefab, transform);
            cardObj.GetComponent<CardUI>().Setup(cardData);
        }

    }
}
