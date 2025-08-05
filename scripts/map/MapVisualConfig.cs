using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MapVisualConfig", menuName = "EZPZ/Map Visual Config")]
public class MapVisualConfig : ScriptableObject
{
    public List<NodeVisualConfig> nodeVisuals;

    public NodeVisualConfig GetVisual(string nodeType, Strata layer)
    {
        return nodeVisuals.Find(v => v.nodeType == nodeType && v.strata == layer);
    }
}