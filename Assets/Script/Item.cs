using System;
using UnityEngine;

[Serializable]
public class Item : IEquatable<Item>
{
    [field: SerializeField]
    public int Id { get; private set; }
    [field: SerializeField]
    public float BaseScorePerSecond { get; private set; }
    [field: SerializeField]
    public float BaseCost { get; private set; }
    [field: SerializeField]
    public float CostMultiplier { get; private set; }

    public bool Equals(Item other)
    {
        return Id == other.Id;
    }
}
