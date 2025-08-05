using System.Collections.Generic;
using UnityEngine;

public enum Strata
{
    Under = -1,
    Middle = 0,
    Above = 1
}

public class MapNode
{    
    public Vector2 position;
    public int column;
    public Strata layer;
    public string nodeType;
    public List<MapNode> outgoing = new List<MapNode>();
    public List<MapNode> incoming = new List<MapNode>();


    public bool visited = false; // Optional metadata
}
