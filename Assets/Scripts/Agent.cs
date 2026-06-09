using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using System.Diagnostics;
using TMPro;
using UnityEditor.SceneManagement;

[RequireComponent(typeof(NavMeshAgent))]
public class Agent : MonoBehaviour
{
    protected NavMeshAgent _navMeshAgent;
    public NavMeshAgent NavMeshAgent { get { return _navMeshAgent; } }

    private OreChunk currentChunk = null;
    public OreChunk CurrentChunk { get { return currentChunk; } set { currentChunk = value; } }

    private Furnace currentFurnace = null;
    public Furnace CurrentFurnace { get { return currentFurnace; } set { currentFurnace = value; } }

    private Chest currentChest = null;
    public Chest CurrentChest { get { return currentChest; } set { currentChest = value; } }

    private int oreCount = 0;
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
        _navMeshAgent = GetComponent<NavMeshAgent>();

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
        UpdateGoals();
        stopwatch = Stopwatch.StartNew();
        plan = planner.BuildPlan(worldState, availableActions, currentGoal);
        stopwatch.Stop();
    }

    protected virtual void UpdateGoals()
    {
        float bestWeight = -1f;
        foreach(ScriptableGoal scriptableGoal in goals) 
        {
            Goal goal = scriptableGoal.GetGoal();
            goal.Evaluate(worldState);
            if(goal.Weight > bestWeight) 
            {
                bestWeight = goal.Weight;
                currentGoal = goal;
            }
        }
    }

    protected virtual void UpdateWorldState() 
    {
        
    }

    public void SetClosestChunk() 
    {
        float closest = Mathf.Infinity;
        foreach (OreChunk chunk in World.Instance.OreChunks)
        {
            float dist = Vector3.Distance(transform.position, chunk.transform.position);
            if (dist < closest)
            {
                closest = dist;
                currentChunk = chunk;
            }
        }
    }

    protected virtual void SetClosestChest()
    {
        float closest = Mathf.Infinity;
        foreach (Chest chest in World.Instance.Chests)
        {
            float dist = Vector3.Distance(transform.position, chest.transform.position);
            if (dist < closest)
            {
                closest = dist;
                currentChest = chest;
            }
        }
    }

    protected virtual void SetClosestFurnace()
    {
        float closest = Mathf.Infinity;
        foreach (Furnace furnace in World.Instance.Furnaces)
        {
            float dist = Vector3.Distance(transform.position, furnace.transform.position);
            if (dist < closest && furnace.CanCraft(oreCount))
            {
                closest = dist;
                currentFurnace = furnace;
            }
        }
    }

    private void UpdatePerception() 
    {
        // TODO: fix when destroyed, leads to long range pickup
        if (currentChunk == null)
            SetClosestChunk();

        if (currentFurnace == null)
            SetClosestFurnace();

        if (currentChest == null)
            SetClosestChest();
    }

    private void PrintPlan()
    {
        if (text)
            text.text = "plan created in: " + stopwatch.Elapsed.TotalMilliseconds.ToString("f3") + "ms";

        if (planText)
        {
            planText.text = "";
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

    public void InvalidatePlan() 
    {
        UpdateGoals();
        stopwatch = Stopwatch.StartNew();
        plan = planner.BuildPlan(worldState, availableActions, currentGoal);
        stopwatch.Stop();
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
            UpdateGoals();
            stopwatch = Stopwatch.StartNew();
            plan = planner.BuildPlan(worldState, availableActions, currentGoal);
            stopwatch.Stop();
        }
    }

    protected virtual void Update()
    {
        UpdatePerception();
        UpdateGoals();
        UpdatePlan();

        if (worldState.CheckProperty(WorldStateProperty.HasOre)) 
        {
            raw.SetActive(true);
        }
        else 
        { 
            raw.SetActive(false); 
        }

        if (worldState.CheckProperty(WorldStateProperty.HasSteel))
        {
            ingot.SetActive(true);
        }
        else
        {
            ingot.SetActive(false);
        }
    }

    public bool ReachedDestination() { return _navMeshAgent.remainingDistance - _navMeshAgent.stoppingDistance <= 0f; }
}
