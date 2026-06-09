using UnityEngine;

[CreateAssetMenu(fileName = "PickupSteelAction", menuName = "Scriptable Objects/PickupSteelAction")]
public class PickupSteelAction : ScriptableAction
{
    public PickupSteel action;

    public override Action GetAction()
    {
        return action;
    }
}
