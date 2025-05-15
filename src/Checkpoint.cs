public partial class Checkpoint : Entity, IPlayerCollider
{
    public void onPlayer(Player p)
    {
        // Update player respawn point
        p.SetRespawnPoint(Position);
    }
}
