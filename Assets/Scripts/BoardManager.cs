using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public static BoardManager Instance;
    public List<string> outerPath = new List<string>();

    void Awake()
    {
        Instance = this;
        BuildOuterPath();
    }

    void BuildOuterPath()
    {
        for (int i = 1; i <= 15; i++) outerPath.Add("s_" + i);
        for (int i = 1; i <= 15; i++) outerPath.Add("w_" + i);
        for (int i = 1; i <= 15; i++) outerPath.Add("n_" + i);
        for (int i = 1; i <= 15; i++) outerPath.Add("e_" + i);
    }

    public int NextIndex(int current, int steps)
    {
        return (current + steps) % outerPath.Count;
    }
}
