using UnityEngine;

[CreateAssetMenu(fileName = "GetIronGoal", menuName = "Scriptable Objects/GetIronGoal")]
public class GetIronGoal : ScriptableGoal
{
    public GetIron goal;

    public override Goal GetGoal()
    {
        return goal;
    }
}
