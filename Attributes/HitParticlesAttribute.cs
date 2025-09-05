using System;
using System.Collections.Generic;
using UnityEngine;

[AttributeUsage(AttributeTargets.Class)]
public class HitParticlesAttribute : Attribute
{
    public Material Particles => loadParticles();
    public string ParticlesPath { get; set; }

    public HitParticlesAttribute(string particlesPath)
    {
        ParticlesPath = particlesPath;
    }

    // per evitare di chiamare Resources.Load ogni volta che si cambia arma
    private static readonly Dictionary<string, Material> particles = new();

    private Material loadParticles()
    {
        if (!particles.ContainsKey(ParticlesPath))
        {
            particles[ParticlesPath] = Resources.Load<Material>(ParticlesPath);
        }

        return particles[ParticlesPath];
    }
}