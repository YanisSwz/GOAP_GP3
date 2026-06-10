using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using System.Diagnostics;
using TMPro;
using UnityEditor.SceneManagement;

[RequireComponent(typeof(NavMeshAgent))]
public class Agent : MonoBehaviour
{
    protected NavMeshAgent navMeshAgent;
    private OreChunk targetChunk = null;
    private Furnace targetFurnace = null;
    private Chest targetChest = null;
    private int oreCount = 0;

    public NavMeshAgent NavMeshAgent { get { return navMeshAgent; } }
    public OreChunk TargetChunk { get { return targetChunk; } set { targetChunk = value; } }
    public Furnace TargetFurnace { get { return targetFurnace; } set { targetFurnace = value; } }
    public Chest TargetChest { get { return targetChest; } set { targetChest = value; } }
    public int OreCount { get { return oreCount; } }
    public void AddOre(int amount) 
    {
        oreCount += amount;
    }

    [SerializeField]
    private TextMeshProUGUI text;
    [SerializeField]
    private TextMeshProUGUI planText;
    [SerializeField]
    private GameObject raw;
    [SerializeField]
    private GameObject ingot;

    [SerializeField]
    private Planner planner;
    [SerializeField]
    private float worldStateUpdateRate = 0.5f;
    private float worldStateUpdateTime = 0f;
    [SerializeField]
    private WorldState worldState;
    [SerializeField]
    private List<ScriptableGoal> goals;
    [SerializeField]
    private List<ScriptableAction> actions = new List<ScriptableAction>();

    public Goal currentGoal = null;
    private List<Action> availableActions = new List<Action>();
    private Plan plan;

    private Stopwatch stopwatch;

    protected virtual void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();

        List<ScriptableGoal> goalsCopy = new List<ScriptableGoal>(goals);
        foreach (ScriptableGoal goal in goalsCopy)
        {
            goals.Remove(goal);
            ScriptableGoal instance = Instantiate(goal);
            goals.Add(instance);
        }

        List<ScriptableAction> actionsCopy = new List<ScriptableAction>(actions);
        foreach (ScriptableAction action in actionsCopy)
        {
            actions.Remove(action);
            ScriptableAction instance = Instantiate(action);
            actions.Add(instance);
            availableActions.Add(instance.GetAction());
            instance.GetAction().SetOwner(this);
        }
    }

    protected virtual void Start()
    {
        BuildPlan();
    }

    protected virtual void UpdateGoals()
    {
        float bestWeight = -1f;
        foreach(ScriptableGoal scriptableGoal in goals) 
        {
            Goal goal = scriptableGoal.GetGoal();
            if (!goal.IsRelevant(worldState))
                continue;

            goal.Evaluate(worldState);
            if(goal.Weight > bestWeight) 
            {
                bestWeight = goal.Weight;
                currentGoal = goal;
            }
        }
    }

    private void UpdateWorldState() 
    {
        if (targetChunk == null || Vector3.Distance(transform.position, targetChunk.transform.position) > navMeshAgent.stoppingDistance + 0.1f)
            worldState.SetProperty(WorldStateProperty.IsNearOre, false);

        if (targetChest == null || Vector3.Distance(transform.position, targetChest.transform.position) > navMeshAgent.stoppingDistance + 0.1f)
            worldState.SetProperty(WorldStateProperty.IsNearChest, false);

        if (targetFurnace == null || Vector3.Distance(transform.position, targetFurnace.transform.position) > navMeshAgent.stoppingDistance + 0.1f)
        {
            worldState.SetProperty(WorldStateProperty.IsNearIronFurnace, false);
            worldState.SetProperty(WorldStateProperty.IsNearAvailableFurnace, false);
        }
        else 
        {
            if (targetFurnace.HasIron() && worldState.CheckProperty(WorldStateProperty.IsNearIronFurnace, CompareType.None))
            {
                worldState.SetProperty(WorldStateProperty.IsNearIronFurnace, true);
            }
            else if (!targetFurnace.HasIron() && worldState.CheckProperty(WorldStateProperty.IsNearIronFurnace))
            {
                worldState.SetProperty(WorldStateProperty.IsNearIronFurnace, false);
                worldState.SetProperty(WorldStateProperty.IsNearAvailableFurnace, true);
            }
            else if(!targetFurnace.CanCraft(oreCount) && worldState.CheckProperty(WorldStateProperty.IsNearAvailableFurnace))
            {
                worldState.SetProperty(WorldStateProperty.IsNearAvailableFurnace, false);
            }
        }

    }

    private void PrintPlan()
    {
        if (text)
            text.text = currentGoal.Name + "\n" + stopwatch.Elapsed.TotalMilliseconds.ToString("f3") + "ms";

        if (planText)
        {
            planText.text = "";
            if (plan == null)
            {
                planText.text = "No plan";
            }
            else
            {
                for (int i = 0; i < plan.actions.Count; ++i)
                {
                    if (plan.actions[i] == plan.currentAction)
                        planText.text += "<u><b>" + plan.actions[i].Name + "</b></u>";
                    else
                        planText.text += plan.actions[i].Name;

                    if (i != plan.actions.Count - 1)
                        planText.text += "-> ";
                }
            }
        }
    }

    public void BuildPlan() 
    {
        UpdateWorldState();
        UpdateGoals();
        stopwatch = Stopwatch.StartNew();
        plan = planner.BuildPlan(worldState, availableActions, currentGoal);
        stopwatch.Stop();
    }

    public void InvalidatePlan() 
    {
        BuildPlan();
    }

    private void UpdatePlan() 
    {
        if (plan != null && !plan.IsComplete)
        {
            plan.Execute(ref worldState);
            PrintPlan();
        }
        else if (plan == null || plan.IsComplete)
        {
            BuildPlan();
        }
    }

    protected virtual void Update()
    {
        if (Time.time >= worldStateUpdateTime + worldStateUpdateRate)
        {
            UpdateWorldState();
            worldStateUpdateTime = Time.time;
        }

        UpdatePlan();

        if (worldState.CheckProperty(WorldStateProperty.HasOre)) 
        {
            raw.SetActive(true);
        }
        else 
        { 
            raw.SetActive(false); 
        }

        if (worldState.CheckProperty(WorldStateProperty.HasIron))
        {
            ingot.SetActive(true);
        }
        else
        {
            ingot.SetActive(false);
        }
    }

    public bool ReachedDestination() { return navMeshAgent.remainingDistance - navMeshAgent.stoppingDistance <= 0f; }
}
