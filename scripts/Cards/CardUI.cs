using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class CardUI : MonoBehaviour
{
    public Text nameText;
    public Text descriptionText;
    public Image artwork;

    public void Setup(CardData data)
    {
        nameText.text = data.cardName;
        descriptionText.text = data.description;
        artwork.sprite = data.artwork;
    }
}