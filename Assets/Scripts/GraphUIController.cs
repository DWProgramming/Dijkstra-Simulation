using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GraphUIController : MonoBehaviour
{
    [Header("Node")]
    public List<Transform> nodes = new List<Transform>();

    [Header("Edge")]
    public Material edgeline_material;
    public float defaultWidth = 0.5f;

    public Color defaultEdgeColor = Color.turquoise;
    public Color relasedEdgeColor = new Color(1f, 0.45f, 0.1f);

    private readonly Dictionary<(int, int), LineRenderer> edgeLines = new Dictionary<(int, int), LineRenderer>();

    public void HandleEdgeAdded(int u, int v, int weight)
    {
        Debug.Log($"HandleEdgeAdded called: {u} -> {v} (w={weight}), active={isActiveAndEnabled}, count={nodes.Count}");
        if (enabled && nodes.Count > 0)
        {
            CreateEdgeLineIfMissing(u, v, weight, defaultWidth, edgeline_material);
        }
    }

    public LineRenderer CreateEdgeLineIfMissing(int u, int v, int weight = 0, float width = 0.1f, Material mat = null)
    {
        Debug.Log("Create Line");
        int a = Mathf.Min(u, v);
        int b = Mathf.Max(u, v);
        var key = (a, b); // a -> b

        if (edgeLines.TryGetValue(key, out LineRenderer existing))
            return existing;

        if (a < 0 || b >= nodes.Count || nodes[a] == null || nodes[b] == null)
        {
            Debug.LogWarning($"노드 인덱스({a}, {b})가 비어 있거나 범위를 벗어났습니다.");
            return null;
        }

        Transform fromNode = nodes[a];
        Transform toNode = nodes[b];

        GameObject lineObj = new GameObject($"Edge_{fromNode.name}_{toNode.name}");
        lineObj.transform.SetParent(transform);

        LineRenderer lr = lineObj.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.useWorldSpace = true;
        lr.SetPosition(0, fromNode.position);
        lr.SetPosition(1, toNode.position);

        lr.startWidth = width;
        lr.endWidth = width;

        lr.startColor = defaultEdgeColor;
        lr.endColor = defaultEdgeColor;

        if (mat != null)
            lr.sharedMaterial = mat;

        edgeLines[key] = lr;

        Vector3 midPoint = (fromNode.position + toNode.position) * 0.5f + Vector3.up * 2;
        GameObject labelObj = new GameObject($"Weight_{fromNode.name}_{toNode.name}");
        
        labelObj.transform.SetParent(transform);
        labelObj.transform.position = midPoint;

        TextMeshPro tmp = labelObj.AddComponent<TextMeshPro>();
        tmp.text = weight.ToString();
        tmp.transform.localRotation = Quaternion.Euler(45f, 0f, 0f);
        tmp.fontSize = 18f;
        tmp.color = defaultEdgeColor;
        tmp.rectTransform.sizeDelta = new Vector2(5f, 5f);
        tmp.alignment = TextAlignmentOptions.Center;



        return lr;
    }

    public void SetEdgeColor(int u, int v, Color color)
    {
        int a = Mathf.Min(u, v);
        int b = Mathf.Max(u, v);

        if (edgeLines.TryGetValue((a, b), out LineRenderer lr) && lr != null)
        {
            lr.startColor = color;
            lr.endColor = color;
            Debug.Log("set edge color");

        }

    }

    public void UpdateNodeUI(int[] distances, bool[] visited)
    {
        for (int i = 0; i < nodes.Count; i++)
        {
            Transform node = nodes[i];

            if (node == null) continue;

            Transform distanceObj = node.Find("Distance");
            if (distanceObj != null && distanceObj.TryGetComponent(out TMP_Text distText))
            {
                string distanceLabel = distances[i] == int.MaxValue ? "INF" : distances[i].ToString();
                distText.SetText($"{distanceLabel}");
            }

            Transform visitedObj = node.Find("Visited");
            if (visitedObj != null && visitedObj.TryGetComponent(out TMP_Text visitedText))
            {
                string visitedLabel = visited[i] ? "T" : "F";
                visitedText.SetText($"{visitedLabel}");
            }
        }
    }


    public void ResetVisuals()
    {
        foreach (var lr in edgeLines.Values)
        {
            if (lr != null)
            {
                lr.startColor = defaultEdgeColor;
                lr.endColor = defaultEdgeColor;
            }
        }

        for (int i = 0; i < nodes.Count; i++)
        {
            Transform node = nodes[i];
            if (node == null) continue;

            Transform distObj = node.Find("Distance");
            if (distObj != null && distObj.TryGetComponent(out TMP_Text distText))
            {
                distText.SetText("distance");
            }

            Transform visObj = node.Find("Visited");
            if (visObj != null && visObj.TryGetComponent(out TMP_Text visText))
            {
                visText.SetText("visited");
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Graph!");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
