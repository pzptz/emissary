using Godot;
using System;

public partial class Conversationalist : Node2D
{
    // Secretly of type DialogicTimeline but we can't use that type because using C# was a mistake
    [Export]
    public Resource timeline;
}
