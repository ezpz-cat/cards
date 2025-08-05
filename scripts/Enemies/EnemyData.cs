using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "Enemies/Enemy")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public int maxHP;
    public Sprite artwork;
    public Strata zoneAffinity;

    public int scrapDrop;
    public int oreDrop;
    public int creditsDrop;
}