using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

[System.Serializable]
public class DepositSteel : Action
{
    public override void Enter(ref WorldState worldState)
    {
        owner.CurrentChest.DepositIron();
        isComplete = true;
        //ApplyEffects(ref worldState);
        worldState.SetProperty(WorldStateProperty.HasSteel, false);
    }
}
