using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;


public class MapGenerator

{
    public int columns = 14;
    public float verticalSpacing = .2f;
    public float horizontalSpacing = .2f;
    private Dictionary<(int, Strata), MapNode> nodes = new Dictionary<(int, Strata), MapNode>();
    public Dictionary<(int, Strata), MapNode> Nodes => nodes;


    void Start()
    {
        GenerateMap();
    }

    string GetRandomNodeType()
    {
        // You can expand this list later
        string[] types = { "combat", "shop" };
        return types[UnityEngine.Random.Range(0, types.Length)];
    }

    public void GenerateMap()
    {
        // 1. Create all nodes
        for (int x = 0; x < columns; x++)
        {
            foreach (Strata layer in Enum.GetValues(typeof(Strata)))
            {
                var node = new MapNode
                {
                    column = x,
                    layer = layer,
                    position = new Vector2(x * horizontalSpacing, (int)layer * verticalSpacing),
                    nodeType = GetNodeType(x)
                };

            nodes[(x, layer)] = node;    
            
            }
        

        }

        // 2. Create connections
        for (int x = 0; x < columns - 1; x++)
        {
            foreach (Strata layer in Enum.GetValues(typeof(Strata)))
            {
                var current = nodes[(x, layer)];

                // Forward same-strata connection (70% chance)
                if (UnityEngine.Random.value < 0.7f)
                    Connect(current, nodes[(x + 1, layer)]);

                // Optional vertical branch (50% chance)
                if (UnityEngine.Random.value < 0.5f)
                {
                    var targets = ValidVerticalTargets(layer);
                    if (targets.Count > 0)
                    {
                        var targetLayer = targets[UnityEngine.Random.Range(0, targets.Count)];
                        Connect(current, nodes[(x + 1, targetLayer)]);
                    }
                }
            }
        }

        // 3. Ensure connectivity (fix unlinked nodes)
        FixConnectivity();
    }

    public MapNode GetStartingNode()
    {
        // Example: return the leftmost MIDDLE node
        foreach (var kvp in nodes)
        {
            var key = kvp.Key;
            if (key.Item1 == 0 && key.Item2 == Strata.Middle)
            {
                return kvp.Value;
            }
        }

        // Fallback if no middle node
        foreach (var kvp in nodes)
        {
            if (kvp.Key.Item1 == 0)
            {
                return kvp.Value;
            }
        }

        Debug.LogWarning("No valid starting node found.");
        return null;
    }

    void Connect(MapNode from, MapNode to)
    {
        from.outgoing.Add(to);
        to.incoming.Add(from);
    }

    List<Strata> ValidVerticalTargets(Strata from)
    {
        if (from == Strata.Middle) return new List<Strata> { Strata.Above, Strata.Under };
        if (from == Strata.Under) return new List<Strata> { Strata.Middle };
        if (from == Strata.Above) return new List<Strata> { Strata.Middle };
        return new List<Strata>()
;
    }

    string GetNodeType(int x)
    {
        if (x == columns - 1)
            return "boss"; // Final column nodes = boss fight

        if (UnityEngine.Random.value < 0.2f)
            return "shop"; // ~20% chance for a shop node

        return "combat"; // Default
    }


    void FixConnectivity()
    {
        for (int x = 1; x < columns; x++)
        {
            foreach (Strata layer in Enum.GetValues(typeof(Strata)))
            {
                var node = nodes[(x, layer)];
                if (node.incoming.Count == 0)
                {
                    var candidates = ValidVerticalTargets(layer)
                        .Select(l => nodes[(x - 1, l)])
                        .ToList();
                    var from = candidates[UnityEngine.Random.Range(0, candidates.Count)];
                    Connect(from, node);
                }
            }
        }

        for (int x = 0; x < columns - 1; x++)
        {
            foreach (Strata layer in Enum.GetValues(typeof(Strata)))
            {
                var node = nodes[(x, layer)];
                if (node.outgoing.Count == 0)
                {
                    var candidates = ValidVerticalTargets(layer)
                        .Select(l => nodes[(x + 1, l)])
                        .ToList();
                    var to = candidates[UnityEngine.Random.Range(0, candidates.Count)];
                    Connect(node, to);
                }
            }
        }
    }
}
