using Godot;

public partial class Checkpoint : Entity, IPlayerCollider
{
    [Export] SpriteFrames openAnimation;
    [Export] SpriteFrames closedAnimation;
    private AnimatedSprite2D sprite;
    public override void _Ready()
    {
        base._Ready();
        sprite = (AnimatedSprite2D)FindChild("AnimatedSprite2D");
        sprite.Play();
        SignalBus.SafeConnect(
            SignalBus.SignalName.CheckpointChanged,
            Callable.From<Player>(OnCheckpointChanged)
        );
    }
    public void onPlayer(Player p)
    {
        // Update player respawn point
        p.SetRespawnPoint(Position);
        SignalBus.Instance?.EmitSignal(SignalBus.SignalName.CheckpointChanged, p);
    }

    public void OnCheckpointChanged(Player p) {
        if (Position == p.spawnpoint) {
            sprite.SpriteFrames = openAnimation;
        } else {
            sprite.SpriteFrames = closedAnimation;
        }
        sprite.Play();
    }
}
