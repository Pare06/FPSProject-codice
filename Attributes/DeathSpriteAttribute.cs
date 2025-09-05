using System;
using System.Collections.Generic;
using UnityEngine;

[AttributeUsage(AttributeTargets.Class)]
public class DeathSpriteAttribute : Attribute
{
    public Sprite Sprite => loadSprite();
    public string SpritePath { get; set; }

    public DeathSpriteAttribute(string spritePath)
    {
        SpritePath = spritePath;
    }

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