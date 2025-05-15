using Godot;

[Tracked]
public partial class DialogueTrigger : Entity, IPlayerCollider
{
    private Node _dialogic;
    // Secretly of type DialogicTimeline but we can't use that type because using C# was a mistake
    [Export]
    public Resource timeline;

    public override void _Ready()
    {
        base._Ready();
        _dialogic = GetNode("/root/Dialogic");
    }
    public void onPlayer(Player p)
    {
        _dialogic.Call("start", timeline);
        QueueFree(); // Delete ourselves to avoid double-triggering
    }
}
