using Godot;

[Tracked]
public partial class Conversationalist : Entity, IPlayerCollider
{
    // Secretly of type DialogicTimeline but we can't use that type because using C# was a mistake
    [Export]
    public Resource timeline;
    public override void _Ready()
    {
        base._Ready();
        ((AnimatedSprite2D)FindChild("AnimatedSprite2D")).Play();
    }
}
