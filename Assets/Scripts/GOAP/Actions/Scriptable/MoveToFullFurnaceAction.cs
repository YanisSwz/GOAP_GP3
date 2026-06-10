using UnityEngine;

[CreateAssetMenu(fileName = "MoveToFullFurnaceAction", menuName = "Scriptable Objects/MoveToFullFurnaceAction")]
public class MoveToFullFurnaceAction : ScriptableAction
{
    public MoveToFullFurnace action;

    public override Action GetAction()
    {
        return action;
    }
}
