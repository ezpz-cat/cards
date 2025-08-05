using UnityEngine;

[CreateAssetMenu(fileName = "NewCard", menuName = "Cards/Card")]
public class CardData : ScriptableObject
{
    public string cardName;
    public string description;
    public int cost;
    public Sprite artwork;
    public int damage;
    public enum Strata { Any, Under, Middle, Above }
    public Strata zoneAffinity;
}
