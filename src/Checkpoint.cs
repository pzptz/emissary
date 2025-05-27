using Godot;

public partial class Checkpoint : Entity, IPlayerCollider
{
    [Signal]
    public delegate void checkpointChangedEventHandler(Player p);
    [Export] SpriteFrames openAnimation;
    [Export] SpriteFrames closedAnimation;
    private AnimatedSprite2D sprite;
    public override void _Ready()
    {
        base._Ready();
        sprite = (AnimatedSprite2D)FindChild("AnimatedSprite2D");
        sprite.Play();
        checkpointChanged += onCheckpointChanged;
    }
    public void onPlayer(Player p)
    {
        // Update player respawn point
        p.SetRespawnPoint(Position);
        EmitSignal(SignalName.checkpointChanged); // FIXME: non-static
    }

    public void onCheckpointChanged(Player p) {
        if (Position == p.spawnpoint) {
            sprite.SpriteFrames = openAnimation;
        } else {
            sprite.SpriteFrames = closedAnimation;
        }
        sprite.Play();
    }
}
