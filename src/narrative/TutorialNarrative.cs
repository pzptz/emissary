using Godot;

public partial class TutorialNarrative : Node2D
{
    [Export] Node2D phase1;
    [Export] PackedScene phase2;
    private Node _dialogic;
    public override void _Ready() { // runs every time the scene loads
        _dialogic = GetNode("/root/Dialogic");
        // Depending on the state of the visited anna flag we need either our first child or our second child enabled
        GodotObject dialogicVariables = (GodotObject)_dialogic.Get("VAR");
        bool talkedToAnna = (bool)dialogicVariables.Call("get_variable", "talked_to_anna");

        if (talkedToAnna) {
            phase1.QueueFree();
            Node2D phaseTwoInstance = (Node2D)phase2.Instantiate();
            AddChild(phaseTwoInstance);
        }
    }
}
