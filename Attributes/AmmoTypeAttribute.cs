using System;

public class AmmoTypeAttribute : Attribute
{
    public AmmoType Type { get; }

    public AmmoTypeAttribute(AmmoType type)
    {
        Type = type;
    }
}