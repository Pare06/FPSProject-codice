using System;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Field)]
public class SingleTypeAttribute : Attribute
{
    public Type SingleType { get; }
    public bool UseAnimations { get; }

    public SingleTypeAttribute(Type singleType, bool useAnimations = true)
    {
        SingleType = singleType;
        UseAnimations = useAnimations;
    }
}