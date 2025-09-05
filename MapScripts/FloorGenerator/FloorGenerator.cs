using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;
using Random = System.Random;

public class FloorGenerator : MonoBehaviour
{
    public int roomWidth = 30, roomLength = 30, doorwayLength = 3, floorLength = 11, floorWidth = 11, rooms = 30, shops = 2, basements = 2;
    public string floorName;

    private Random random;

    void Start()
    {
        random = GameManager.Run.Random;
        CreateFloor();
        GameManager.Run.stopwatch.Start();
    }

    void CreateFloor()
    {
        int roomsCount = 0, enemiesCount = 0;

        rooms /= 2;
        rooms += shops + 1; // shop + boss

        Room[,] floor = new Room[floorLength, floorWidth];
        List<(int x, int y)> coords = new();
        List<(int x, int y)> extendableCoords = new();

        int xPos = floorLength - 1, yPos = floorWidth / 2;

        floor[xPos, yPos] = new(RoomType.Start);
        coords.Add((xPos, yPos));

        for (int i = 0; i < rooms; i++)
        {
            int tempX = xPos, tempY = yPos, xDir, yDir;
            do
            {
                if (extendableCoords.Count > 0)
                {
                    IEnumerable<int> indexes = Enumerable.Range(0, extendableCoords.Count);
                    IEnumerable<float> weights = indexes.Select(index => index * (coords[index].y == HighestY(floor) ? 3f : 1f));
                        
                    int pickedIndex = WeightedRandom(indexes, weights);

                    (tempX, tempY) = extendableCoords[pickedIndex];
                }

                xPos = tempX;
                yPos = tempY;
                xDir = 0;
                yDir = 0;

                switch (random.Next(4))
                {
                    case 0:
                        xDir = 1;
                        break;
                    case 1:
                        xDir = -1;
                        break;
                    case 2:
                        yDir = 1;
                        break;
                    case 3:
                        yDir = -1;
                        break;
                }

            } while (xPos + xDir < 0 || xPos + xDir == floorLength || yPos + yDir < 0 || yPos + yDir == floorWidth - 1 || floor[xPos + xDir, yPos + yDir] != null);

            floor[xPos + xDir, yPos + yDir] = new Room(RoomType.Normal);
            xPos += xDir;
            yPos += yDir;
            coords.Add((xPos, yPos));
            roomsCount++;
            if (!(xPos + xDir < 0 || xPos + xDir == floorLength || yPos + yDir < 0 || yPos + yDir == floorWidth - 1 || floor[xPos + xDir, yPos + yDir] != null))
            {
                floor[xPos + xDir, yPos + yDir] = new Room(RoomType.Normal);
                xPos += xDir;
                yPos += yDir;
                coords.Add((xPos, yPos));
                roomsCount++;
            }
            extendableCoords.Add((xPos, yPos));
        }

        int highestX = -1;
        for (int x = 0; x < floorLength; x++)
        {
            for (int y = 0; y < floorWidth; y++)
            {
                if (floor[x, y] != null)
                {
                    highestX = x;
                    goto found_x;
                }
            }
        }

        found_x:
        (int x, int y) bossCoords = coords.Where(c => c.x == highestX).OrderBy(_ => random.Next()).First();
        floor[bossCoords.x, bossCoords.y].Type = RoomType.Boss;

        var shopCoords = coords.Where(c => c != bossCoords && !(c.x == floorLength - 1 && c.y == floorWidth / 2)).OrderBy(_ => random.Next()).Take(shops);
        shopCoords.ToList().ForEach(c => floor[c.x, c.y].Type = RoomType.Shop);

        var basementCoords = coords.Where(c => c != bossCoords && !shopCoords.Contains(c) && !(c.x == floorLength - 1 && c.y == floorWidth / 2)).OrderBy(_ => random.Next()).Take(basements);
        // basementCoords.ToList().ForEach(c => floor[c.x, c.y].Type = RoomType.Basement);

        IEnumerable<GameRoom> gameRooms = Resources.LoadAll<GameObject>($"Rooms/{floorName}").Select(r => r.GetComponent<GameRoom>()).Where(r => r != null);
        Stopwatch sw = Stopwatch.StartNew();
        Dictionary<(int x, int y), GameObject> roomObjects = new();

        for (int i = 0; i < floorLength; i++)
        {
            for (int j = 0; j < floorWidth; j++)
            {
                Room room = floor[i, j];

                if (room != null && room.Type != RoomType.Basement) // togli la seconda condizione quando ci sono tutte le stanze
                {
                    GameRoom picked = PickRandomRoom(gameRooms.Where(r => r.roomType == room.Type && ContainsAll(r.availableDoors, GetTouchingDoors(coords, i, j))));
                    GameObject instantiated = Instantiate(picked.gameObject, new Vector3(i * (roomLength + doorwayLength * 2), 0, j * (roomWidth + doorwayLength * 2)), Quaternion.identity);

                    roomObjects[(i, j)] = instantiated;

                    enemiesCount += instantiated.GetComponentsInChildren<Enemy>(true).Length;
                }
            }
        }

        for (int i = 0; i < floorLength; i++)
        {
            for (int j = 0; j < floorWidth; j++)
            {
                if (floor[i, j] != null && roomObjects[(i, j)].GetComponent<GameRoom>().hasDoors)
                {
                    Doors toRemove = GetTouchingDoors(coords, i, j);

                    if (toRemove.HasFlag(Doors.PosX)) RemoveWall(roomObjects[(i, j)], "PositiveX");
                    if (toRemove.HasFlag(Doors.NegX)) RemoveWall(roomObjects[(i, j)], "NegativeX");
                    if (toRemove.HasFlag(Doors.PosZ)) RemoveWall(roomObjects[(i, j)], "PositiveZ");
                    if (toRemove.HasFlag(Doors.NegZ)) RemoveWall(roomObjects[(i, j)], "NegativeZ");
                }
            }
        }

        GameManager.Run.TotalEnemies += enemiesCount;
        GameManager.Run.TotalRooms += roomsCount;
    }

    private static int HighestY(Room[,] floor)
    {
        int highest = -1;
        for (int i = 0; i < floor.GetLength(0); i++)
        {
            for (int j = 0; j < floor.GetLength(1); j++)
            {
                if (floor[i, j] != null)
                {
                    highest = j;
                    break;
                }
            }
        }

        return highest;
    }

    private GameRoom PickRandomRoom(IEnumerable<GameRoom> rooms)
    {
        return WeightedRandom(rooms, rooms.Select(r => r.weight));
    }

    private T WeightedRandom<T>(IEnumerable<T> list, IEnumerable<float> weights)
    {
        double totalWeight = weights.Sum();
        double pick = random.NextDouble() * totalWeight;

        for (int i = 0; i < list.Count(); i++)
        {
            T room = list.ElementAt(i);

            if (pick < weights.ElementAt(i))
            {
                return room;
            }

            pick -= weights.ElementAt(i);
        }

        return default; // non dovrebbe mai arrivare qui
    }

    private static void RemoveWall(GameObject obj, string wallName)
    {
        foreach (Transform child in obj.transform.GetChild(0))
        {
            GameObject go = child.gameObject;
            if (go.name == wallName)
            {
                Destroy(go);
            }
        }
    }

    private static Doors GetTouchingDoors(IEnumerable<(int x, int y)> coords, int x, int y)
    {
        Doors touchingDoors = Doors.None;

        foreach (var c in coords)
        {
            int xDist = Math.Abs(c.x - x);
            int yDist = Math.Abs(c.y - y);
            if (xDist + yDist == 1)
            {
                if (x - c.x == 1) touchingDoors |= Doors.NegX;
                if (x - c.x == -1) touchingDoors |= Doors.PosX;
                if (y - c.y == 1) touchingDoors |= Doors.NegZ;
                if (y - c.y == -1) touchingDoors |= Doors.PosZ;
            }
        }

        return touchingDoors;
    }

    private static bool ContainsAll(Doors toCheck, Doors mustHave)
    {
        return ((int)toCheck & (int)mustHave) == (int)mustHave;
    }
}
