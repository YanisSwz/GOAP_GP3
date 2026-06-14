using System.Collections.Generic;
using UnityEngine;

public class ForwardNode
{
    public ForwardNode(ForwardNode _parent, WorldProperty _worldState, Action _action, float _cost)
    {
        parent = _parent;
        worldState = _worldState;
        action = _action;
        cost = _cost;
    }

    public ForwardNode parent;
    public WorldProperty worldState;
    public Action action;
    public float cost;
}

public class BackwardNode
{
    public BackwardNode(BackwardNode _parent, Goal _goal, Action _action, float _cost)
    {
        parent = _parent;
        goal = _goal;
        action = _action;
        cost = _cost;
    }

    public BackwardNode parent;
    public Goal goal;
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

    public void Execute(ref WorldProperty worldState)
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
    #region Forward
    private List<ForwardNode> BuildPlanGraph(ForwardNode parent, List<ForwardNode> leaves, List<Action> availableActions, Goal goal)
    {
        foreach (Action action in availableActions)
        {
            if (!action.CheckPreconditions(parent.worldState))
                continue;

            WorldProperty newWorldState = action.ApplyEffects(parent.worldState);
            ForwardNode node = new ForwardNode(parent, newWorldState, action, parent.cost + action.GetCost(parent.worldState));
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
    public Plan BuildPlanForward(WorldProperty worldState, List<Action> availableActions, Goal goal)
    {
        if (goal.GoalAchieved(worldState))
            return null;

        List<ForwardNode> planGraph = new List<ForwardNode>();
        ForwardNode start = new ForwardNode(null, worldState, null, 0f);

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

        ForwardNode node = planGraph[bestPlan];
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
    #endregion

    #region Backward
    private List<BackwardNode> BuildPlanGraphBackward(BackwardNode child, List<BackwardNode> roots, List<Action> availableActions, WorldProperty initialWorldState, int depth = 0)
    {
        foreach (Action action in availableActions)
        {
            // If at least one added or removed property contributes towards the goal
            if (!action.PartiallySatisfies(child.goal))
                continue;

            Goal regressedGoal = action.RegressEffects(child.goal);
            // Check preconditions coherency against regressed goal
            if (!action.CheckPreconditions(regressedGoal))
                continue;

            // Check mustNotHave preconditions directly against initial state
            if (!initialWorldState.CheckProperty(action.MustNotHaveProperties, CompareType.None))
                continue;

            BackwardNode node = new BackwardNode(child, regressedGoal, action, child.cost + action.GetCost(initialWorldState));
            if (regressedGoal.GoalAchieved(initialWorldState))
            {
                roots.Add(node);
            }
            else
            {
                List<Action> actionsSubset = new List<Action>(availableActions);
                actionsSubset.Remove(action);
                BuildPlanGraphBackward(node, roots, actionsSubset, initialWorldState, depth + 1);
            }
        }
        return roots;
    }

    public Plan BuildPlanBackward(WorldProperty initialWorldState, List<Action> availableActions, Goal goal)
    {
        if (goal.GoalAchieved(initialWorldState))
            return null;

        List<BackwardNode> planGraph = new List<BackwardNode>();
        BackwardNode start = new BackwardNode(null, goal, null, 0f);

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

        BackwardNode node = planGraph[bestPlan];
        float cost = planGraph[bestPlan].cost;
        List<Action> plan = new List<Action>();
        while (node.parent != null)
        {
            plan.Add(node.action);
            node = node.parent;
        }
        return new Plan(plan, cost);
    }
    #endregion
}
