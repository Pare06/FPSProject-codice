using System;

[AttributeUsage(AttributeTargets.Class)]
public class DualTypeAttribute : Attribute
{
    public Type DualType { get; }

    public DualTypeAttribute(Type dualType)
    {
        DualType = dualType;
    }
}
