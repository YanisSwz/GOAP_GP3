using UnityEngine;

[CreateAssetMenu(fileName = "MoveToChestAction", menuName = "Scriptable Objects/MoveToChestAction")]
public class MoveToChestAction : ScriptableAction
{
    public MoveToChest action;

    public override Action GetAction()
    {
        return action;
    }
}
