using UnityEngine;
using UnityEngine.SceneManagement;

public class CombatController : MonoBehaviour
{
    public void EndCombat()
    {
        string returnTo = GameManager.Instance.lastSceneName;
        if (!string.IsNullOrEmpty(returnTo))
        {
            SceneManager.LoadScene(returnTo);
        }
        else
        {
            SceneManager.LoadScene("MapScene"); // fallback
        }
    }
}
