public class SlowingTerrain : PlayerTriggerable
{
    public float slowAmount;

    public override void TriggerEnter(PlayerManager player)
    {
        player.slowedBy = slowAmount;
    }

    public override void TriggerStay(PlayerManager player)
    {
        
    }

    public override void TriggerExit(PlayerManager player)
    {
        player.slowedBy = 0f;
    }
}