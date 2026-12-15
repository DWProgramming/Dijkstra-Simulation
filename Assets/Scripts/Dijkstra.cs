using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.UIElements;

public class Dijkstra : MonoBehaviour
{
    [Header("Edge")]
    public Color defaultEdgeColor = Color.turquoise;
    public Color relasedEdgeColor = new Color(1f, 0.45f, 0.1f);

    [Header("UI")]
    public UIController uiController;
    public GraphUIController graphUIController;

    private Graph graph;

    private Coroutine dijkstraRountine;

    void SetupGraph()
    {
        graph = new Graph(7);
        graph.OnEdgeAdded += graphUIController.HandleEdgeAdded;

        graph.AddEdge(3, 0, 4); // D - A
        graph.AddEdge(3, 4, 2); // D - E
        graph.AddEdge(0, 2, 3); // A - C
        graph.AddEdge(0, 4, 4); // A - E
        graph.AddEdge(4, 2, 4); // E - C
        graph.AddEdge(4, 6, 5); // E - G
        graph.AddEdge(2, 6, 5); // C - G
        graph.AddEdge(2, 5, 5); // C - F
        graph.AddEdge(2, 1, 2); // C - B
        graph.AddEdge(1, 5, 2); // B - F
        graph.AddEdge(6, 5, 5); // G - F

        graph.AddVertexData(0, "A");
        graph.AddVertexData(1, "B");
        graph.AddVertexData(2, "C");
        graph.AddVertexData(3, "D");
        graph.AddVertexData(4, "E");
        graph.AddVertexData(5, "F");
        graph.AddVertexData(6, "G");

    }

    public string GetPath(int[] predecessors, string startVertex, string endVertex)
    {
        if (predecessors == null)
            throw new ArgumentNullException(nameof(predecessors));

        int startIdx = Array.IndexOf(graph.VertexData, startVertex);
        int endIdx = Array.IndexOf(graph.VertexData, endVertex);

        if (startIdx == -1)
            throw new ArgumentException($"Start vertex '{startVertex}' not found.", nameof(startVertex));
        if (endIdx == -1)
            throw new ArgumentException($"End vertex '{endVertex}' not found.", nameof(endVertex));

        if (startIdx == endIdx)
            return graph.VertexData[startIdx];

        if (predecessors[endIdx] == -1)
        {
            return $"No path from {startVertex} to {endVertex}";
        }

        // ui
        for (int u = 0; u < graph.Size - 1; u++)
        {
            for (int v = u + 1; v < graph.Size; v++)
            {
                graphUIController.SetEdgeColor(u, v, defaultEdgeColor);
            }
        }

        // start from the end index
        List<string> path = new List<string>();
        int current = endIdx;
        int a, b;
        while (current != -1)
        {
            path.Add(graph.VertexData[current]);
            a = current;
            if (current == startIdx)
                break;
            current = predecessors[current];
            b = current;
            graphUIController.SetEdgeColor(a, b, relasedEdgeColor);
        }
        path.Reverse();
        return string.Join("->", path);

    }

    public IEnumerator Dijkstra_1(string startVertexData, string endVertexData = null, float stepDelay = 1f, Action<string> onComplete = null)
    {
        int startVertex = Array.IndexOf(graph.VertexData, startVertexData);
        int endVertex = Array.IndexOf(graph.VertexData, endVertexData);
        Debug.Log($"Start: {startVertexData}, End: {endVertexData}");
        uiController.UpdateDesitnationUI($"Start: {startVertexData}, End: {endVertexData}");

        if (startVertex == -1)
            throw new ArgumentException($"Vertex data '{startVertexData}' not found.", nameof(startVertexData));

        int[] distances = new int[graph.Size];
        bool[] visited = new bool[graph.Size];
        int[] predecessors = new int[graph.Size];

        for (int i = 0; i < graph.Size; i++)
        {
            distances[i] = int.MaxValue;
            visited[i] = false;
            predecessors[i] = -1;
        }

        distances[startVertex] = 0;
        uiController.UpdateDistanceUI(distances);
        uiController.UpdateVisitedUI(visited);
        uiController.UpdatePredecessorUI(predecessors);
        graphUIController.UpdateNodeUI(distances, visited);
        yield return new WaitForSeconds(stepDelay);

        for (int count = 0; count < graph.Size; count++)
        {
            int minDistance = int.MaxValue;
            int u = -1;

            // next starting vertex (u)
            for (int i = 0; i < graph.Size; i++)
            {
                if (!visited[i] && distances[i] < minDistance)
                {
                    minDistance = distances[i];
                    u = i;
                }
            }

            visited[u] = true;
            uiController.UpdateVisitedUI(visited);
            graphUIController.UpdateNodeUI(distances, visited);
            yield return new WaitForSeconds(stepDelay);

            if (u == -1 || u == endVertex)
            {
                string currentLabel = u != -1 ? graph.VertexData[u] : "None";
                Debug.Log($"Breaking out of loop. Current vertex: {currentLabel}");
                Debug.Log($"Distances: [{string.Join(", ",distances)}]");
                break;
            }

            for (int v = 0; v < graph.Size; v++)
            {
                int weight = graph.AdjMatrix[u, v]; // u -> v
                if (weight != 0 && !visited[v] && distances[u] != int.MaxValue)
                {
                    int alt = distances[u] + weight;
                    if (alt < distances[v])
                    {
                        distances[v] = alt;
                        predecessors[v] = u;
                    }
                    graphUIController.SetEdgeColor(u, v, relasedEdgeColor);
                    uiController.UpdateDistanceUI(distances);
                    uiController.UpdatePredecessorUI(predecessors);
                    graphUIController.UpdateNodeUI(distances, visited);
                    yield return new WaitForSeconds(stepDelay);
                }
            }

        }

        string path = GetPath(predecessors, startVertexData, endVertexData);

        onComplete?.Invoke(path);
    }
    public void RestartDijkstra()
    {
        if (dijkstraRountine == null)
        {
            graphUIController.ResetVisuals();
            dijkstraRountine = StartCoroutine(Dijkstra_1("D", "F", 3f, path =>
            {
                Debug.Log("최종 Path: " + path);
                dijkstraRountine = null;
            }));
        }
    }

    void Awake()
    {
        SetupGraph();

        Debug.Log("AdjMatrix");
        for (int i = 0; i < graph.Size; i++)
        {
            string row = "";
            for (int j = 0; j < graph.Size; j++)
            {
                row += $"{graph.AdjMatrix[i, j],3} ";
            }
            Debug.Log($"Row {i} ({graph.VertexData[i]}): [{row.TrimEnd()}]");
        }

        Debug.Log($"VertexData: [{string.Join(", ", graph.VertexData)}]");
        uiController.verticesInfo.SetText(string.Join("     ", graph.VertexData));
    }

    void Start()
    {

        dijkstraRountine = StartCoroutine(Dijkstra_1("D", "F", 3f, path =>
        {
            Debug.Log("최종 Path: " + path);
            dijkstraRountine = null;
        }));
    }

    void Update()
    {
        uiController.playButton.onClick.AddListener(RestartDijkstra);
    }
}
