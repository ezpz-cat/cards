using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Vector3 savedCameraPosition;
    public string lastSceneName;
    public MapNode currentNode;

    public Dictionary<(int, Strata), MapNode> map;


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Persist across scenes
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartNewRun()
    {
        Debug.Log("Generating map...");
        MapGenerator generator = new MapGenerator();
        generator.GenerateMap();
        map = generator.Nodes;

        if (map == null || map.Count == 0)
        {
            Debug.LogError("Map was not generated correctly!");
        }

        currentNode = generator.GetStartingNode();

        Debug.Log("Loading MapScene...");
        SceneManager.LoadScene("MapScene");
    }


    public void LoadNode(MapNode node)
    {
        if (currentNode != null)
            currentNode.visited = true;

        currentNode = node;

        // Save the current scene name before switching
        MapSceneController.Instance.StartCoroutine(DelayedSceneLoad(node));
    }
    private IEnumerator DelayedSceneLoad(MapNode node)
    {
        // 👉 Lerp camera to the clicked node
       // yield return MapSceneController.Instance.FocusCameraOnNode(node);

        // ⏳ Optional small pause after arriving
        yield return new WaitForSeconds(0.5f);

        // 🚪 Now switch scenes
        switch (node.nodeType)
        {
            case "combat":
                UnityEngine.SceneManagement.SceneManager.LoadScene("CombatScene");
                break;
            case "shop":
                UnityEngine.SceneManagement.SceneManager.LoadScene("ShopScene");
                break;
            case "boss":
                UnityEngine.SceneManagement.SceneManager.LoadScene("BossScene");
                break;
            default:
                Debug.LogWarning("Unhandled node type!");
                break;
        }
    }

}
