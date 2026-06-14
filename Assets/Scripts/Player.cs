using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField]
    private Material focusedMat;
    [SerializeField]
    private TextMeshProUGUI text;
    [SerializeField]
    private TextMeshProUGUI planText;

    private Agent focusedAgent = null;
    private Material originalMat;

    public void Update()
    {
        if (focusedAgent) 
            PrintPlan();   
    }

    private void PrintPlan()
    {
        if (text)
            text.text = focusedAgent.PlannintingType.ToString() + "\n" + focusedAgent.CurrentGoal.Name + "\n" + focusedAgent.PlanCreationTime.ToString("f3") + "ms";

        if (planText)
        {
            planText.text = "";
            if (focusedAgent.Plan == null)
            {
                planText.text = "No plan";
            }
            else
            {
                for (int i = 0; i < focusedAgent.Plan.actions.Count; ++i)
                {
                    if (focusedAgent.Plan.actions[i] == focusedAgent.Plan.currentAction)
                        planText.text += "<u><b>" + focusedAgent.Plan.actions[i].Name + "</b></u>";
                    else
                        planText.text += focusedAgent.Plan.actions[i].Name;

                    if (i != focusedAgent.Plan.actions.Count - 1)
                        planText.text += "-> ";
                }
                planText.text += "\nCost: " + focusedAgent.Plan.cost;
            }
        }
    }

    private void SelectAgent() 
    {
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit raycastInfo;
        if (Physics.Raycast(ray, out raycastInfo, Mathf.Infinity))
        {
            if (raycastInfo.collider.gameObject.TryGetComponent<Agent>(out Agent hitAgent))
            {
                if(focusedAgent)
                    focusedAgent.GetComponentInChildren<Renderer>().material = originalMat;

                focusedAgent = hitAgent;
                originalMat = focusedAgent.GetComponentInChildren<Renderer>().material;
                focusedAgent.GetComponentInChildren<Renderer>().material = focusedMat;
            }
        }
    }

    public void OnSelect(InputAction.CallbackContext context)
    {
        if(context.started)
            SelectAgent();
    }
}
