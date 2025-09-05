using System;

public class StatsAttribute : Attribute
{
    public string Damage { get; }
    public string FireRate { get; }
    public string AmmoCount { get; }
    public string Accuracy { get; }
    public string Name { get; }
    public string Description { get; }

    public StatsAttribute(string damage, string fireRate, string ammoCount, string accuracy, string name, string description)
    {
        Damage = damage;
        FireRate = fireRate;
        AmmoCount = ammoCount;
        Accuracy = accuracy;
        Name = name;
        Description = description;
    }
}