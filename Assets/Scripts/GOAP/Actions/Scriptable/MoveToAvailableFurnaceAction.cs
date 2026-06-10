using UnityEngine;

[CreateAssetMenu(fileName = "MoveToAvailableFurnaceAction", menuName = "Scriptable Objects/MoveToAvailableFurnaceAction")]
public class MoveToAvailableFurnaceAction : ScriptableAction
{
    public MoveToAvailableFurnace action;

    public override Action GetAction()
    {
        return action;
    }
}
