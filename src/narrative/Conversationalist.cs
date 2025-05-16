using System;
using Godot;
using Wax.Col;

[Tracked]
public partial class Conversationalist : Entity, IPlayerCollider
{
    // Secretly of type DialogicTimeline but we can't use that type because using C# was a mistake
    [Export]
    public Resource timeline;
}
