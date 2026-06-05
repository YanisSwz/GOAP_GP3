using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using TMPro;
using UnityEngine;

public class Agent : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI text;

    [SerializeField]
    private Planner planner;
    [SerializeField]
    private WorldState worldState;
    [SerializeField]
    private List<Goal> goals;
    [SerializeField]
    private List<Action> actions;

    public void Start()
    {
        worldState.SetProperty(WorldStateProperty.IsHurt, true);

        List<Node> plan = new List<Node>();
        Node start = new Node(null, worldState, null, 0);

        Stopwatch stopWatch = new Stopwatch();
        stopWatch.Start();
        plan = planner.BuildPlan(start, plan, actions, goals[0]);
        stopWatch.Stop();

        if (plan.Count == 0)
        {
            text.text += "Failed to create plan !";
            return;
        }

        // We pick and print the first plan
        Node node = plan[0]; 
        List<Action> sequence = new List<Action>();
        while (node.parent != null) 
        {
            sequence.Add(node.action);
            node = node.parent;
        }
        sequence.Reverse();

        text.text += sequence[0].Name;
        for (int i = 1; i < sequence.Count; ++i) 
        {
            text.text += " -> " + sequence[i].Name;
        }
        text.text += "\nplan created in: " + stopWatch.Elapsed.TotalMilliseconds.ToString("f3") + "ms";
    }
}
