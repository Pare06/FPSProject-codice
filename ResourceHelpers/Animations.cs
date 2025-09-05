using System;
using System.Reflection;
using UnityEngine;

public static class Animations
{
    public static void Play(Weapon weapon, WeaponAnimation type, HandType hand)
    {
        Weapon singleWeapon = weapon;

        if (singleWeapon is DualWeapon dual && weapon.GetType().GetCustomAttribute<SingleTypeAttribute>().UseAnimations)
        {
            singleWeapon = (Weapon) Activator.CreateInstance(dual.GetSingleType());
        }

        string lowerType = singleWeapon.GetType().Name.ToLower();
        string animName = type.ToString();

        Animator animator = hand == HandType.Left ? Instances.LeftAnimator : Instances.RightAnimator;
        animator.Play($"{lowerType}{animName}");
    }

    public static void Play(Animator animator, EntityAnimation type)
    {
        string lowerType = animator.gameObject.name.ToLower();
        string animName = type.ToString();

        animator.Play($"{lowerType}{animName}");
    }

    public static void EmptyAnimation(this Animator animator)
    {
        animator.Play("empty");
    }
}

public enum WeaponAnimation
{
    Idle,
    Shoot,
    Reload,
    Throw,
    PickUp,
    SwapIn, // uguale a pickup?
    SwapOut
}

public enum EntityAnimation
{
    Front,
    Left,
    FrontLeft,
    Right,
    FrontRight,
    Back,
    Death,
    Damage,
    BackLeft,
    BackRight,
    Explode,
    Shoot
}

public enum HandType
{
    Left,
    Right
}