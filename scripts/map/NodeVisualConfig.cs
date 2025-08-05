
using UnityEngine;

[CreateAssetMenu(fileName = "NodeVisualConfig", menuName = "Map/Node Visual Config")]
public class NodeVisualConfig : ScriptableObject
{
    public string nodeType; // e.g., "shop", "combat", etc.
    public Strata strata;   // custom enum for layer/strata
    public Sprite sprite;
    public Color borderColor; // Optional: use for glow or outline
}
