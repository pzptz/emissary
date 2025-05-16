using Godot;
using Godot.Collections;

public partial class TutorialNarrative : Node2D
{
    private Node _dialogic;
    public override void _Ready() {
        _dialogic = GetNode("/root/Dialogic");
        // Depending on the state of the visited anna flag we need either our first child or our second child enabled
        GodotObject dialogicVariables = (GodotObject)_dialogic.Get("VAR");
        bool talkedToAnna = (bool)dialogicVariables.Call("get_variable", "talked_to_anna");
        GD.Print("Talked to Anna: " + talkedToAnna);
    }
}
