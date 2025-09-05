using System.Reflection;

public static class Items
{
    public static readonly string Key = "KEY";

    public static string ToGameItem(this UnityItem item)
    {
        FieldInfo field = typeof(Items).GetField(item.ToString(), BindingFlags.Public | BindingFlags.Static);
        return (string) field!.GetValue(null);
    }
}

// per fare che gli item escono nell'inspector
public enum UnityItem
{
    Key
}