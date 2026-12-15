using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public TextMeshProUGUI verticesInfo;
    public TextMeshProUGUI distancesInfo;
    public TextMeshProUGUI visitedInfo;
    public TextMeshProUGUI predecessorsInfo;
    public Button playButton;
    public TextMeshProUGUI destinationInfo;

    public void UpdateDistanceUI(int[] distances)
    {
        string[] formatted = new string[distances.Length];
        for (int i = 0; i < distances.Length; i++)
        {
            formatted[i] = distances[i] == int.MaxValue ? "INF" : distances[i].ToString();
        }
        distancesInfo.SetText(string.Join(" ", formatted));
    }

    public void UpdateVisitedUI(bool[] visited)
    {
        visitedInfo.SetText(string.Join(" ", visited));
    }

    public void UpdatePredecessorUI(int[] predecessors)
    {
        predecessorsInfo.SetText(string.Join(" ", predecessors));
    }

    public void UpdateDesitnationUI(string destination)
    {
        destinationInfo.SetText(destination);
    }
}


