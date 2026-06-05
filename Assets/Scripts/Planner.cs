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

[System.Serializable]
public class Planner
{
    public List<Node> BuildPlan(Node parent, List<Node> leaves, List<Action> availableActions, Goal goal) 
    {
        foreach (Action action in availableActions) 
        {
            if (!action.CheckPreconditions(parent.worldState))
                continue;

            WorldState newWorldState = action.ApplyEffects(parent.worldState);
            Node node = new Node(parent, newWorldState, action, parent.cost + action.Cost);
            if (goal.GoalAchieved(newWorldState)) 
            {
                leaves.Add(node);
                continue;
            }
            else 
            {
                List<Action> actionsSubset = new List<Action>(availableActions);
                actionsSubset.Remove(action);
                BuildPlan(node, leaves, actionsSubset, goal);
            }
        }
        return leaves;
    }
}
