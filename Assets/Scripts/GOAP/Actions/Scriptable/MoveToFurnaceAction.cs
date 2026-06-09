using UnityEngine;

[CreateAssetMenu(fileName = "MoveToFurnaceAction", menuName = "Scriptable Objects/MoveToFurnaceAction")]
public class MoveToFurnaceAction : ScriptableAction
{
    public MoveToFurnace action;

    public override Action GetAction()
    {
        return action;
    }
}
