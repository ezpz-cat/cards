using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapNodeView : MonoBehaviour
{
    public MapNode data;
    private SpriteRenderer spriteRenderer;
    private GameObject glow;
    public MapVisualConfig visualConfig; // assign in Inspector or via controller


    public void Init(MapNode node, MapVisualConfig config)
    {
        data = node;
        visualConfig = config;
        glow = transform.Find("Glow")?.gameObject;

        float spacingX = 50f;
        float spacingY = 50f;
        transform.position = new Vector3(node.position.x * spacingX, node.position.y * spacingY, 0);

        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            Debug.LogWarning($"MapNodeView: No SpriteRenderer found on {gameObject.name}");
            return;
        }

        ApplyVisual();
    }

    void ApplyVisual()
    {
        if (visualConfig == null)
        {
            Debug.LogWarning("MapVisualConfig not assigned.");
            return;
        }

        var matched = visualConfig.GetVisual(data.nodeType, data.layer);
        if (matched != null)
        {
            spriteRenderer.sprite = matched.sprite;

            // Optional border/glow color
            if (glow != null)
            {
                var glowRenderer = glow.GetComponent<SpriteRenderer>();
                if (glowRenderer != null)
                    glowRenderer.color = matched.borderColor;
            }
        }
        else
        {
            Debug.LogWarning($"No visual config found for {data.nodeType} at {data.layer}");
        }
    }


    public void OnMouseDown()
    {
        if (MapSceneController.Instance.IsNodeSelectable(data))
        {
            data.visited = true;
            GameManager.Instance.savedCameraPosition = Camera.main.transform.position; // Save current camera position (optional fallback)
            GameManager.Instance.savedCameraPosition = transform.position + new Vector3(0, 0, -10f);

            GameManager.Instance.LoadNode(data);

            // NEW: Tell camera to follow this node
            if (CameraFollowLerp.Instance != null)
            {
                CameraFollowLerp.Instance.Follow(transform.position);
            }
        }
    }

    void Update()
    {
        if (glow != null)
        {
            glow.SetActive(MapSceneController.Instance.IsNodeSelectable(data));
        }
    }
  
}
