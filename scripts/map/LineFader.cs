using UnityEngine;

public class LineFader : MonoBehaviour
{
    public LineRenderer line;
    public MapNode from;
    public MapNode to;


    private Color normalColor = Color.gray;
    private Color activeColor = Color.white;

    void Update()
    {
        if (GameManager.Instance.currentNode != null && GameManager.Instance.currentNode == from)
        {
            if (GameManager.Instance.currentNode.outgoing.Contains(to))
            {
                line.startColor = activeColor;
                line.endColor = activeColor;
            }
            else
            {
                line.startColor = normalColor;
                line.endColor = normalColor;
            }
        }
        else
        {
            line.startColor = normalColor;
            line.endColor = normalColor;
        }
    }
}