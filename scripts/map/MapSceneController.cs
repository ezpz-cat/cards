using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapSceneController : MonoBehaviour
{
    public static MapSceneController Instance;

    [Header("Prefabs & Parents")]
    public GameObject nodePrefab;
    public Transform nodeParent;
    public GameObject connectionLinePrefab;
    public Transform lineContainer;
    public MapNode from;
    public MapNode to;
    public LineRenderer line;
    public MapVisualConfig visualConfig;

    private Dictionary<MapNode, MapNodeView> nodeToViewMap = new Dictionary<MapNode, MapNodeView>();

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.savedCameraPosition != Vector3.zero)
            {
                Camera.main.transform.position = GameManager.Instance.savedCameraPosition;
            }
            else if (GameManager.Instance.currentNode != null)
            {
                Camera.main.transform.position = new Vector3(
                    GameManager.Instance.currentNode.position.x,
                    GameManager.Instance.currentNode.position.y,
                    -10f); // Make sure the camera z is correct!
            }
        }

        foreach (Transform child in nodeParent)
            Destroy(child.gameObject);

        foreach (Transform child in lineContainer)
            Destroy(child.gameObject);

        nodeToViewMap.Clear();

        // Spawn nodes and cache their views
        foreach (var kvp in GameManager.Instance.map)
        {
            MapNode node = kvp.Value;

            GameObject obj = Instantiate(nodePrefab, nodeParent);
            obj.transform.localScale = Vector3.one;
            MapNodeView view = obj.GetComponent<MapNodeView>();
            view.Init(node, visualConfig);

            nodeToViewMap[node] = view;
        }

        // Draw connection lines
        foreach (var kvp in GameManager.Instance.map)
        {
            MapNode fromNode = kvp.Value;

            if (!nodeToViewMap.TryGetValue(fromNode, out var fromView))
                continue;

            foreach (MapNode toNode in fromNode.outgoing)
            {
                if (nodeToViewMap.TryGetValue(toNode, out var toView))
                {
                    DrawLine(fromView.transform.position, toView.transform.position, fromNode, toNode);
                }
            }
        }
    }

    void DrawLine(Vector3 start, Vector3 end, MapNode fromNode, MapNode toNode)
    {
        GameObject lineObj = Instantiate(connectionLinePrefab, lineContainer);
        LineRenderer line = lineObj.GetComponent<LineRenderer>();

        if (line == null)
        {
            Debug.LogError("Missing LineRenderer on connectionLinePrefab!");
            return;
        }

        line.useWorldSpace = true;
        line.positionCount = 2;
        line.SetPosition(0, start);
        line.SetPosition(1, end);

        LineFader fader = lineObj.AddComponent<LineFader>();
        fader.line = line;
        fader.from = fromNode;
        fader.to = toNode;
    }

    //public IEnumerator FocusCameraOnNode(MapNode node)
    //{
        //Transform cam = Camera.main.transform;
        //Vector3 start = cam.position;
        //Vector3 target = new Vector3(node.position.x, node.position.y, cam.position.z);

        //float duration = 0.8f;
        //float t = 0f;

        //while (t < duration)
       // {
           // t += Time.deltaTime;
            //float normalizedTime = t / duration;
            //float eased = normalizedTime < 0.5f
             //   ? 2f * normalizedTime * normalizedTime
                //: -1f + (4f - 2f * normalizedTime) * normalizedTime; // ✅ Ease-out
           // cam.position = Vector3.Lerp(start, target, eased);
            //yield return null;
        //}

        //cam.position = target;
    //}

    public bool IsNodeSelectable(MapNode target)
    {
        var current = GameManager.Instance.currentNode;
        return current == null || current.outgoing.Contains(target);
    }
}
