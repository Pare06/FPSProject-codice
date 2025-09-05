using TMPro;
using UnityEngine;

public static class Instances
{
    // setta tutti questi in awake()

    public static GameObject Player;
    public static PlayerManager PlayerManager;
    public static Transform CameraTransform;
    public static SpriteRenderer Crosshair;
    public static SpriteRenderer Hitmarker;
    public static Sprite HitmarkerSprite;
    public static Sprite DeadHitmarkerSprite;

    public static Animator LeftAnimator;
    public static Animator RightAnimator;
    public static AudioSource AudioSource;
    public static TMP_Text LeftAmmoCounter;
    public static TMP_Text RightAmmoCounter;
    public static TMP_Text RemainingAmmoCounter;
    public static TMP_Text InteractText;
    public static TMP_Text HealthText;
    public static GameObject WeaponStats;
    public static TMP_Text LeftPreviewText;
    public static TMP_Text RightPreviewText;

    public static ParticleSystem BurnParticles;
    public static ParticleSystem BleedParticles;

    [RuntimeInitializeOnLoadMethod]
    private static void LoadResources()
    {
        BurnParticles = Resources.Load<ParticleSystem>("Particle Systems/BurnParticles");
        BleedParticles = Resources.Load<ParticleSystem>("Particle Systems/BleedParticles");
    }
}