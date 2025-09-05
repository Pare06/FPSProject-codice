[PassiveItem("Lifesaver", Rarity.Rare)]
public class Lifesaver : PassiveItem
{
    private int healsLeft = 2;

    public override void Add(PlayerManager player)
    {
        player.DamageTaken += TryHeal;
        player.passiveItems.Add(this);
    }

    public override void Remove(PlayerManager player)
    {
        player.DamageTaken -= TryHeal;
        player.passiveItems.Remove(this);
    }

    private void TryHeal(float before, float after, PlayerManager player)
    {
        float threshold = PlayerManager.maxHealth / 5;
        float healAmount = PlayerManager.maxHealth * 0.8f;

        if (after <= threshold)
        {
            player.health += healAmount;
        }

        healsLeft--;

        if (healsLeft == 0)
        {
            Remove(player);
        }
    }
}
