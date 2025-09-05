using System;
using System.Diagnostics;

public class RunData
{
    public int Seed;
    public Random Random;
    public Stopwatch stopwatch;
    public int EnemiesKilled = 0;
    public int TotalEnemies = 0;
    public int RoomsCleared = 0;
    public int TotalRooms = 0;
    public string FloorName;
    public int ItemCount = 0;
    public int FloorsCleared = 0; // TODO aggiungi da questo in giù
    public int SecretsFound = 0;
    public int TotalSecrets = 0;

    public RunData(int seed)
    {
        Random = new(seed);
        Seed = seed;
        stopwatch = new();
    }

    public string DeathText()
    {
        stopwatch.Stop();
        TimeSpan time = stopwatch.Elapsed;

        return "Sei morto!\n\n" +
               $"Nemici uccisi: {EnemiesKilled / TotalEnemies * 100}%\n" +
               $"Stanze completate: {RoomsCleared / TotalRooms * 100}%\n" +
               $"Oggetti raccolti: {ItemCount}\n\n" +
               $"Morto a {FloorName}, in {(int) time.TotalMinutes}:{time.Seconds}";
    }
}