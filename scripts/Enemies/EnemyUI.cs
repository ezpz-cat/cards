using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class EnemyUI : MonoBehaviour
{
    public Text nameText;
    public Image artwork;
    public Slider hpSlider;

    private int currentHP;
    private EnemyData data;

    public void Setup(EnemyData enemyData)
    {
        data = enemyData;
        currentHP = data.maxHP;
        nameText.text = data.enemyName;
        artwork.sprite = data.artwork;
        hpSlider.maxValue = currentHP;
        hpSlider.value = currentHP;
    }

    public void TakeDamage(int amount)
    {
        currentHP -= amount;

        if (hpSlider != null)
            hpSlider.value = currentHP;
        else
            Debug.LogWarning($"EnemyUI on {gameObject.name} has no hpSlider assigned!");

        if (currentHP <= 0)
        {
            GiveDrops();
            Destroy(gameObject);
            if (TurnManager.Instance != null)
            {
                TurnManager.Instance.CheckCombatEnd();
            }
            else
            {
                Debug.LogWarning("TurnManager.Instance was null during enemy death.");
            }

        }
    }

    void GiveDrops()
    {
        if (data == null)
        {
            Debug.LogError($"EnemyUI on {gameObject.name} tried to drop loot but data was null!");
            return;
        }

        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.scrap += data.scrapDrop;
            PlayerStats.Instance.ore += data.oreDrop;
            PlayerStats.Instance.credits += data.creditsDrop;
        }
        else
        {
            Debug.LogError("PlayerStats.Instance is null when trying to GiveDrops");
        }
    }

    public IEnumerator PerformAction()
    {
        Debug.Log($"{data.enemyName} attacks!");

        // TODO: Apply damage to player here
        // Example: PlayerHealth.Instance.TakeDamage(data.attackPower);

        yield return new WaitForSeconds(0.5f);
    }

}
