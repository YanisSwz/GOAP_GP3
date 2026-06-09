using UnityEngine;

[CreateAssetMenu(fileName = "ScriptableAction", menuName = "Scriptable Objects/ScriptableAction")]
public class ScriptableAction : ScriptableObject
{
    public virtual Action GetAction() { return null; }
}
