public class Room
{
    public RoomType Type;

    public Room(RoomType type)
    {
        Type = type;
    }
}

public enum RoomType
{
    Start,
    Normal,
    Boss,
    Shop,
    Basement
}