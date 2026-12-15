using System;
using UnityEngine;

public class Graph 
{
    public int[,] AdjMatrix { get; private set; }
    public int Size { get; private set; }
    public string[] VertexData { get; private set; }

    // Edge Added!
    public event Action<int, int, int> OnEdgeAdded;

    public Graph(int size)
    {
        if (size < 0)
            throw new ArgumentOutOfRangeException(nameof(size), "Size must be non-negative.");

        // set size and initialize
        Size = size;
        AdjMatrix = new int[size, size];
        VertexData = new string[size];

        for (int i = 0; i < Size; i++)
        {
            string row = "";
            for (int j = 0; j < Size; j++)
            {
                row += $"{AdjMatrix[i, j],3} ";
            }
            Debug.Log($"Row {i} ({VertexData[i]}): [{row.TrimEnd()}]");
        }

        for (int i = 0; i < size; i++)
        {
            VertexData[i] = string.Empty;
        }
        Debug.Log($"VertexData: [{string.Join(", ", VertexData)}]");
    }

    public bool IsValidIndex(int index)
    {
        return index >= 0 && index < Size;
    }

    public void AddEdge(int u, int v, int weight)
    {
        // add edges + weights
        if (IsValidIndex(u) && IsValidIndex(v))
        {
            AdjMatrix[u, v] = weight;
            AdjMatrix[v, u] = weight; // undirected graph

            OnEdgeAdded?.Invoke(u, v, weight); // not null -> invoke
        }
    }

    public void AddVertexData(int vertex, string data)
    {
        if (IsValidIndex(vertex))
        {
            VertexData[vertex] = data ?? string.Empty; // null¿Ã∏È empty
        }
    }
}
