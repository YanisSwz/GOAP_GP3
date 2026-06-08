using UnityEngine;

[CreateAssetMenu(fileName = "MoveToOreAction", menuName = "Scriptable Objects/MoveToOreAction")]
public class MoveToOreAction : ScriptableAction
{
    public MoveToOre action;

    public override Action GetAction() { return action; }
}
