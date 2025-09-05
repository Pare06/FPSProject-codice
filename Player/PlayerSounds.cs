using System;
using System.Reflection;
using UnityEngine;

public class PlayerSounds : MonoBehaviour
{
    public AudioClip gunShoot;
    public AudioClip gunReload;
    public AudioClip gunThrow;

    public void Play(Weapon weapon, SoundType type)
    {
        Weapon singleWeapon = weapon;

        if (singleWeapon is DualWeapon dual)
        {
            singleWeapon = (Weapon) Activator.CreateInstance(dual.GetSingleType());
        }

        string lowerType = singleWeapon.GetType().Name.ToLower();
        string soundName = type.ToString();
        string fieldName = $"{lowerType}{soundName}";

        fieldName = "gunReload"; // TODO rimuovere quando ci sono i suoni

        FieldInfo field = GetType().GetField(fieldName, BindingFlags.Public | BindingFlags.Instance);
        Debug.Log(field);
        AudioClip sound = field!.GetValue(this) as AudioClip;
        Debug.Log(sound);
        Instances.AudioSource.PlayOneShot(sound);
    }
}

public enum SoundType
{
    Shoot,
    Reload,
    Throw
}