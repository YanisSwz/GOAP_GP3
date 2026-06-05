using System;
using UnityEngine;

[Flags]
public enum WorldStateProperty
{
    None = 0,
    IsEnemyDead = 1 << 1,
    HasWeapon = 1 << 2,
    IsNearWeapon = 1 << 3,
    IsNearEnemy = 1 << 4,
    IsHurt = 1 << 5
}

public enum CompareType
{
    Any,
    All,
    Exact,
    None
}

[System.Serializable]
public class WorldState
{
    public WorldState(WorldState other) 
    {
        properties = other.properties;
    }

    [SerializeField]
    private WorldStateProperty properties = WorldStateProperty.None;
    public WorldStateProperty Properties { get { return properties; } }

    public void SetProperty(WorldStateProperty property, bool value)
    {
        properties = value ? (properties | property) : (properties & ~property);
    }

    public bool CheckProperty(WorldStateProperty property, CompareType compareType = CompareType.All)
    {
        switch (compareType)
        {
            case CompareType.Any:
                return (properties & property) != 0;
            case CompareType.All:
                return (properties & property) == property;
            case CompareType.Exact:
                return properties == property;
            case CompareType.None:
                return (properties & property) == 0;

            default:
                return false;
        }
    }
}
