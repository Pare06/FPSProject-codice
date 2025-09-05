public partial class PlayerManager
{
    public delegate void ShotEventHandler(Weapon weapon, HandType hand, PlayerManager player);

    public delegate void DamageEventHandler(float before, float after, PlayerManager player);

    public delegate void ReloadEventHandler(Weapon weapon, PlayerManager player);

    public event ShotEventHandler ShotFired;
    public event DamageEventHandler DamageTaken;
    public event ReloadEventHandler ReloadDone;
}