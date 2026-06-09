using UnityEngine;

[CreateAssetMenu(fileName = "SmeltOreAction", menuName = "Scriptable Objects/SmeltOreAction")]
public class SmeltOreAction : ScriptableAction
{
    public SmeltOre action;

    public override Action GetAction()
    {
        return action;
    }
}
