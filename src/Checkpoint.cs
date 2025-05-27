using Godot;

public partial class Checkpoint : Entity, IPlayerCollider
{
    [Export] SpriteFrames openAnimation;
    private AnimatedSprite2D sprite;
    public override void _Ready()
    {
        base._Ready();
        sprite = (AnimatedSprite2D)FindChild("AnimatedSprite2D");
        sprite.Play();
    }
    public void onPlayer(Player p)
    {
        // Update player respawn point
        p.SetRespawnPoint(Position);

        // swap out animation
        sprite.SpriteFrames = openAnimation;
        sprite.Play();
    }
}
