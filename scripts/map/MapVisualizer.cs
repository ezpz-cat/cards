using System.Collections.Generic;
using UnityEngine;

public class MapVisualizer : MonoBehaviour
{
    public MapGenerator mapGenerator; // Assign in Inspector

    private void OnDrawGizmos()
    {
        if (mapGenerator == null || mapGenerator.Nodes == null) return;

        Gizmos.color = Color.white;

        foreach (var node in mapGenerator.Nodes.Values)
        {
            // Draw node point
            Vector3 pos = new Vector3(node.position.x, node.position.y, 0);
            Gizmos.color = GetColorForStrata(node.layer);
            Gizmos.DrawSphere(pos, 0.2f);

            // Draw connections
            Gizmos.color = Color.gray;
            foreach (var target in node.outgoing)
            {
                Vector3 targetPos = new Vector3(target.position.x, target.position.y, 0);
                Gizmos.DrawLine(pos, targetPos);
            }
        }
    }

    private Color GetColorForStrata(Strata layer)
    {
        switch (layer)
        {
            case Strata.Above: return new Color(0.84f, 0.83f, 0.63f); // light tan
            case Strata.Middle: return new Color(0.53f, 0.63f, 0.59f); // muted green
            case Strata.Under: return new Color(0.36f, 0.30f, 0.32f); // deep purple
            default: return Color.white;
        }
    }
}
