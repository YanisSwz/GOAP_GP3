using System;
using UnityEngine;

[Flags]
public enum WorldStateProperty
{
    None = 0,
    HasOre = 1 << 1,
    HasIron = 1 << 2,
    IsNearOre = 1 << 3,
    IsNearIronFurnace = 1 << 4,
    IsNearAvailableFurnace = 1 << 5,
    IsNearChest = 1 << 6
}

public enum CompareType
{
    Any,
    All,
    Exact,
    None
}

[System.Serializable]
public class WorldProperty
{
    public WorldProperty() { }

    public WorldProperty(WorldProperty other) 
    {
        properties = other.properties;
    }

    public WorldProperty(WorldStateProperty _properties) 
    {
        properties = _properties;
    }

    [SerializeField]
    private WorldStateProperty properties = WorldStateProperty.None;
    public WorldStateProperty Properties { get { return properties; } set { properties = value; } }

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
