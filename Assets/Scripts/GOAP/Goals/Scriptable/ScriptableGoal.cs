using UnityEngine;

[CreateAssetMenu(fileName = "ScriptableGoal", menuName = "Scriptable Objects/ScriptableGoal")]
public class ScriptableGoal : ScriptableObject
{
    public virtual Goal GetGoal() {  return null; }
}
