using System.Collections.Generic;
using UnityEngine;

public class Node
{
    public Node(Node _parent, WorldState _worldState, Action _action, float _cost)
    {
        parent = _parent;
        worldState = _worldState;
        action = _action;
        cost = _cost;
    }

    public Node parent;
    public WorldState worldState;
    public Action action;
    public float cost;
}

public class Plan
{
    public Plan(List<Action> _actions, float _cost)
    {
        actions = _actions;
        cost = _cost;
        currentActionIndex = 0;
        currentAction = null;
        isComplete = false;
    }

    public List<Action> actions = new List<Action>();
    public float cost = 0f;
    public int currentActionIndex = 0;
    public Action currentAction = null;
    private bool isComplete = false;
    public bool IsComplete { get { return isComplete; } }

    public void Execute(ref WorldState worldState)
    {
        if (actions.Count == 0)
        {
            Debug.LogWarning("Plan is empty");
            return;
        }

        if (currentAction == null && currentActionIndex == 0)
        {
            currentAction = actions[0];
            currentAction.Enter(ref worldState);
        }
        else if (currentAction.IsComplete)
        {
            currentAction.Exit();
            ++currentActionIndex;
            if (currentActionIndex == actions.Count)
            {
                isComplete = true;
                return;
            }
            currentAction = actions[currentActionIndex];
            currentAction.Enter(ref worldState);
        }
        else
        {
            currentAction.Execute(ref worldState);
        }
    }
}


[System.Serializable]
public class Planner
{
    private List<Node> BuildPlanGraph(Node parent, List<Node> leaves, List<Action> availableActions, Goal goal)
    {
        foreach (Action action in availableActions)
        {
            if (!action.CheckPreconditions(parent.worldState))
                continue;

            WorldState newWorldState = action.ApplyEffects(parent.worldState);
            Node node = new Node(parent, newWorldState, action, parent.cost + action.GetCost(parent.worldState));
            if (goal.GoalAchieved(newWorldState))
            {
                leaves.Add(node);
            }
            else
            {
                List<Action> actionsSubset = new List<Action>(availableActions);
                actionsSubset.Remove(action);
                BuildPlanGraph(node, leaves, actionsSubset, goal);
            }
        }
        return leaves;
    }

    private List<Node> BuildPlanGraphBackward(Node child, List<Node> roots, List<Action> availableActions, WorldState initialWorldState)
    {
        foreach (Action action in availableActions)
        {
            if(!action.PartiallySatisfies(child.worldState))
                continue;

            WorldState regressedWorldState = action.RegressEffects(child.worldState);
            if (!action.CheckPreconditions(regressedWorldState))
                continue;

            Node node = new Node(child, regressedWorldState, action, child.cost + action.GetCost(regressedWorldState));
            if(regressedWorldState.CheckProperty(initialWorldState.Properties, CompareType.Exact)) 
            {
                roots.Add(node);
            }
            else 
            {
                List<Action> actionsSubset = new List<Action>(availableActions);
                actionsSubset.Remove(action);
                BuildPlanGraphBackward(node, roots, actionsSubset, initialWorldState);
            }
        }
        return roots;
    }

    public Plan BuildPlanForward(WorldState worldState, List<Action> availableActions, Goal goal)
    {
        if (goal.GoalAchieved(worldState))
            return null;

        List<Node> planGraph = new List<Node>();
        Node start = new Node(null, worldState, null, 0);

        planGraph = BuildPlanGraph(start, planGraph, availableActions, goal);
        if (planGraph.Count == 0)
        {
            Debug.LogWarning("Failed to create plan");
            return null;
        }

        float bestPlanValue = Mathf.Infinity;
        int bestPlan = -1;
        for (int i = 0; i < planGraph.Count; ++i)
        {
            if (planGraph[i].cost < bestPlanValue)
            {
                bestPlanValue = planGraph[i].cost;
                bestPlan = i;
            }
        }

        Node node = planGraph[bestPlan];
        float cost = planGraph[bestPlan].cost;
        List<Action> plan = new List<Action>();
        while (node.parent != null)
        {
            plan.Add(node.action);
            node = node.parent;
        }
        plan.Reverse();
        return new Plan(plan, cost);
    }

    public Plan BuildPlanBackward(WorldState initialWorldState, List<Action> availableActions, Goal goal) 
    {
        if (goal.GoalAchieved(initialWorldState))
            return null;

        List<Node> planGraph = new List<Node>();
        Node start = new Node(null, goal.GetWorldState(), null, 0);

        planGraph = BuildPlanGraphBackward(start, planGraph, availableActions, initialWorldState);
        if (planGraph.Count == 0)
        {
            Debug.LogWarning("Failed to create plan");
            return null;
        }

        float bestPlanValue = Mathf.Infinity;
        int bestPlan = -1;
        for (int i = 0; i < planGraph.Count; ++i)
        {
            if (planGraph[i].cost < bestPlanValue)
            {
                bestPlanValue = planGraph[i].cost;
                bestPlan = i;
            }
        }

        Node node = planGraph[bestPlan];
        float cost = planGraph[bestPlan].cost;
        List<Action> plan = new List<Action>();
        while (node.parent != null)
        {
            plan.Add(node.action);
            node = node.parent;
        }
        return new Plan(plan, cost);
    }
}
