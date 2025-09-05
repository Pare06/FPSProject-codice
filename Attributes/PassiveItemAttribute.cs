using System;

public class PassiveItemAttribute : Attribute
{
    public string Name { get; }
    public float Rarity { get; }

    public PassiveItemAttribute(string name, float rarity)
    {
        Name = name;
        Rarity = rarity;
    }
}