using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using Random = System.Random;

public static class Extensions
{
    public static Enemy ToEnemy(this GameObject gameObject)
    {
        return gameObject.GetComponent<Enemy>();
    }

    public static PlayerManager ToManager(this GameObject gameObject)
    {
        return gameObject.GetComponent<PlayerManager>();
    }

    public static Type GetDualType(this Weapon weapon)
    {
        return weapon.GetType().GetCustomAttribute<DualTypeAttribute>()?.DualType;
    }

    public static AmmoType AmmoType(this Weapon weapon)
    {
        Type type = weapon.GetSingleType();

        return type.GetCustomAttribute<AmmoTypeAttribute>().Type;
    }

    public static Type GetSingleType(this Weapon weapon)
    {
        if (weapon is not DualWeapon)
        {
            return weapon.GetType();
        }

        return weapon.GetType().GetCustomAttribute<SingleTypeAttribute>()?.SingleType;
    }

    private static AnimatorClipInfo[] GetClipInfos(this Animator animator)
    {
        return animator.IsInTransition(0) ? animator.GetNextAnimatorClipInfo(0) : animator.GetCurrentAnimatorClipInfo(0);
    }

    public static string AnimationName(this Animator animator)
    {
        var clips = GetClipInfos(animator);
        if (clips.Length == 0)
        {
            return string.Empty;
        }

        return clips[0].clip.name;
    }

    public static bool IsIdle(this Animator animator)
    {
        var clipInfos = GetClipInfos(animator);
        return clipInfos.Length == 0 || clipInfos[0].clip.name.Contains("Idle");
    }

    // in secondi
    public static float RemainingAnimationTime(this Animator animator, string idleAnimation = "")
    {
        AnimatorClipInfo[] clipInfos;
        float normalizedTime;

        if (animator.IsInTransition(0))
        {
            clipInfos = animator.GetNextAnimatorClipInfo(0);
            normalizedTime = animator.GetNextAnimatorStateInfo(0).normalizedTime;
        }
        else
        {
            clipInfos = animator.GetCurrentAnimatorClipInfo(0);
            normalizedTime = animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
        }

        if (clipInfos.Length == 0 || clipInfos[0].clip.name == idleAnimation) return 0;

        float clipLength = clipInfos[0].clip.length;
        float passedPercent = normalizedTime % 1f;
        float passed = clipLength * passedPercent;
        float remaining = clipLength - passed;

        return remaining;
    }

    public static T RandomElement<T>(this T[] arr, Random random)
    {
        if (!arr.Any())
        {
            return default;
        }

        return arr[random.Next(arr.Length)];
    }

    public static T RandomElement<T>(this IEnumerable<T> list, Random random)
    {
        if (!list.Any())
        {
            return default;
        }

        return list.ElementAt(random.Next(list.Count()));
    }
}
