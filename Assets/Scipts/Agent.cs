using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using System.Diagnostics;
using TMPro;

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

    [SerializeField]
    private TextMeshProUGUI text;
    [SerializeField]
    private TextMeshProUGUI planText;

    [SerializeField]
    private Planner planner;
    [SerializeField]
    private WorldState worldState;
    [SerializeField]
    private List<Goal> goals;
    [SerializeField]
    private List<ScriptableAction> actions = new List<ScriptableAction>();

    private List<Action> availableActions = new List<Action>();
    private Plan plan;

    protected virtual void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();

        List<ScriptableAction> copy = new List<ScriptableAction>(actions);
        foreach (ScriptableAction action in copy)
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
        Stopwatch stopwatch = Stopwatch.StartNew();
        plan = planner.BuildPlan(worldState, availableActions, goals[0]);
        stopwatch.Stop();
        text.text = "plan created in: " + stopwatch.Elapsed.TotalMilliseconds.ToString("f3") + "ms";
    }

    protected virtual void Update() 
    {
        if(currentChunk == null) 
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

        if (currentFurnace == null)
        {
            float closest = Mathf.Infinity;
            foreach (Furnace furnace in World.Instance.Furnaces)
            {
                float dist = Vector3.Distance(transform.position, furnace.transform.position);
                if (dist < closest)
                {
                    closest = dist;
                    currentFurnace = furnace;
                }
            }
        }

        if (currentChest == null)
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

        if (plan != null && !plan.IsComplete)
        {
            plan.Execute(ref worldState);
            planText.text = "";
            for (int i = 0; i < plan.actions.Count; ++i) 
            {
                if (plan.actions[i] == plan.currentAction)
                    planText.text += "<u><b>" + plan.actions[i].Name + "</b></u>";
                else
                    planText.text += plan.actions[i].Name;
                
                if(i != plan.actions.Count - 1)
                    planText.text += "-> ";
            }
        }
    }

    public bool ReachedDestination() { return _navMeshAgent.remainingDistance - _navMeshAgent.stoppingDistance <= 0f; }
}
