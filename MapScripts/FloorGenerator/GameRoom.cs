using System;
using UnityEngine;

public class GameRoom : MonoBehaviour
{
    public RoomType roomType = RoomType.Normal;
    public float weight = 1;
    public Doors availableDoors = Doors.All;
    public bool hasDoors = true;

    private int secrets;
}

[Flags]
public enum Doors
{
    None = 0,
    PosX = 1,
    PosZ = 2,
    NegX = 4,
    NegZ = 8,
    All = PosX | PosZ | NegX | NegZ
}