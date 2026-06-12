using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEngine;

public class DebugAgent : MonoBehaviour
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
        Stopwatch stopWatch = new Stopwatch();
        stopWatch.Start();
        Plan plan = planner.BuildPlanForward(worldState, actions, goals[0]);
        stopWatch.Stop();

        if (plan != null)
        {
            text.text += "\n" + plan.actions[0].Name;
            for (int j = 1; j < plan.actions.Count; ++j)
            {
                text.text += " -> " + plan.actions[j].Name;
            }
            text.text += "\n" + plan.actions.Count + " plan(s) created";
            text.text += "\nplan(s) created in: " + stopWatch.Elapsed.TotalMilliseconds.ToString("f3") + "ms";
        }
    }
}
