using System;
using System.Collections.Generic;
using UnityEngine;

[AttributeUsage(AttributeTargets.Class)]
public class AnimatorControllerAttribute : Attribute
{
    public RuntimeAnimatorController Controller => loadController();
    public string ControllerPath { get; set; }

    public AnimatorControllerAttribute(string controllerPath)
    {
        ControllerPath = controllerPath;
    }

    // per evitare di chiamare Resources.Load ogni volta che si cambia arma
    private static readonly Dictionary<string, RuntimeAnimatorController> animations = new();

    private RuntimeAnimatorController loadController()
    {
        if (!animations.ContainsKey(ControllerPath))
        {
            animations[ControllerPath] = Resources.Load<RuntimeAnimatorController>(ControllerPath);
        }

        return animations[ControllerPath];
    }
}
