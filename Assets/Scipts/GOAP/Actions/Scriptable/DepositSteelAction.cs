using UnityEngine;

[CreateAssetMenu(fileName = "DepositSteelAction", menuName = "Scriptable Objects/DepositSteelAction")]
public class DepositSteelAction : ScriptableAction
{
    public DepositSteel action;

    public override Action GetAction()
    {
        return action;
    }
}
