using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using System.Linq;
using TMPro;

[RequireComponent(typeof(NavMeshAgent))]
public class Agent : MonoBehaviour
{
    protected NavMeshAgent _navMeshAgent;
    public NavMeshAgent NavMeshAgent { get { return _navMeshAgent; } }

    private GameObject _currentTarget = null;
    private OreChunk currentChunk = null;
    public OreChunk CurrentChunk { get { return currentChunk; } set { currentChunk = value; } }
    
    private Furnace currentFurnace = null;
    public Furnace CurrentFurnace { get { return currentFurnace; } set { currentFurnace = value; } }

    [SerializeField]
    private TextMeshProUGUI text;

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
        plan = planner.BuildPlan(worldState, availableActions, goals[0]);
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

        if (plan != null && !plan.IsComplete)
        {
            plan.Execute(ref worldState);
            text.text = plan.currentAction.ToString();
        }
    }

    public bool ReachedDestination() { return _navMeshAgent.remainingDistance - _navMeshAgent.stoppingDistance <= 0f; }
}
