public class NoOxygenZone : PlayerTriggerable
{
    public override void TriggerEnter(PlayerManager player)
    {
        player.DepleteOxygen();
    }

    public override void TriggerStay(PlayerManager player)
    {
    }

    public override void TriggerExit(PlayerManager player)
    {
        player.RestoreOxygen();
    }
}
