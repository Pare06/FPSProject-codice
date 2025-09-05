using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public static class GameManager
{
    public static int Seed = -1;
    public static RunData Run;

    public static readonly List<(Type item, float rarity)> Items = new();
    public static readonly HashSet<float> Rarities = new();

    [RuntimeInitializeOnLoadMethod]
    private static void LoadItems()
    {
        IEnumerable<Type> items = Assembly.GetExecutingAssembly().GetTypes().Where(t => typeof(PassiveItem).IsAssignableFrom(t) && t != typeof(PassiveItem));

        foreach (var item in items)
        {
            PassiveItemAttribute attr = item.GetCustomAttribute<PassiveItemAttribute>();
            Items.Add((item, attr.Rarity));
            Rarities.Add(attr.Rarity);
        }
    }

    public static PassiveItem RandomItem(float rarity = -1)
    {
        NewRun(); // TODO DA TOGLIERE
        if (Mathf.Approximately(rarity, -1))
        {
            rarity = WeightedRandom(Rarities, Rarities);
        }
        
        Type picked = Items.Where(i => Mathf.Approximately(i.rarity, rarity)).RandomElement(Run.Random).item;

        return (PassiveItem)Activator.CreateInstance(picked);
    }

    public static void NewRun()
    {
        if (Seed == -1)
        {
            Seed = Environment.TickCount;
        }

        Run = new(Seed);
    }

    public static T WeightedRandom<T>(IEnumerable<T> list, IEnumerable<float> weights)
    {
        double totalWeight = weights.Sum();
        double pick = Run.Random.NextDouble() * totalWeight;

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
}