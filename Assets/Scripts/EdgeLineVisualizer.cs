using UnityEngine;

public class EdgeLineVisualizer : MonoBehaviour
{
    public Transform nodeA;
    public Transform nodeB;
    public Transform nodeC;
    public Transform nodeD;
    public Transform nodeE;
    public Transform nodeF;
    public Transform nodeG;
    public Material edgeline_material;
    public LineRenderer CreateEdgeLine(Transform fromNode, Transform toNode, float width = 0.1f, Material mat = null)
    {
        GameObject lineObj = new GameObject($"Edge_{fromNode.name}_{toNode.name}");
        lineObj.transform.SetParent(transform);

        LineRenderer lr = lineObj.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.useWorldSpace = true;
        lr.SetPosition(0, fromNode.position);
        lr.SetPosition(1, toNode.position);

        lr.startWidth = width;
        lr.endWidth = width;

        if (mat != null)
            lr.sharedMaterial = mat;

        return lr;
    }
    void Start()
    {
        CreateEdgeLine(nodeD, nodeA, 0.1f, edgeline_material);
        CreateEdgeLine(nodeD, nodeE, 0.1f, edgeline_material);
        CreateEdgeLine(nodeA, nodeC, 0.1f, edgeline_material);
        CreateEdgeLine(nodeA, nodeE, 0.1f, edgeline_material);
        CreateEdgeLine(nodeE, nodeC, 0.1f, edgeline_material);
        CreateEdgeLine(nodeE, nodeG, 0.1f, edgeline_material);
        CreateEdgeLine(nodeC, nodeG, 0.1f, edgeline_material);
        CreateEdgeLine(nodeC, nodeB, 0.1f, edgeline_material);
        CreateEdgeLine(nodeG, nodeF, 0.1f, edgeline_material);
        CreateEdgeLine(nodeB, nodeF, 0.1f, edgeline_material);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
