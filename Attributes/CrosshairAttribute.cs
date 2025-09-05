using System;
using System.Collections.Generic;
using UnityEngine;

[AttributeUsage(AttributeTargets.Class)]
public class CrosshairAttribute : Attribute
{
    public Sprite Sprite => loadSprite();
    public string SpritePath { get; set; }

    public CrosshairAttribute(string spritePath)
    {
        SpritePath = spritePath;
    }

    // per evitare di chiamare Resources.Load ogni volta che si cambia arma
    private static readonly Dictionary<string, Sprite> sprites = new();

    private Sprite loadSprite()
    {
        if (!sprites.ContainsKey(SpritePath))
        {
            sprites[SpritePath] = Resources.Load<Sprite>(SpritePath);
        }

        return sprites[SpritePath];
    }
}