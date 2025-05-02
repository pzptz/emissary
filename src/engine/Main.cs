using Godot;
using System;

public partial class Main : Node2D{
  [Export] 
  string firstlevelpath = "";
  Node2D Gameplay;
  public static float GLOBSCALE {get; private set;} = 4;

  Level currentLevel = null;
  public static Main instance;
  public override void _Ready()
  {
    base._Ready();
    GD.Print(firstlevelpath);
    Gameplay = new Node2D();
    Gameplay.Name = "Gameplay";
    Gameplay.Scale = new Vector2(GLOBSCALE, GLOBSCALE); // Apply 4x scale here
    AddChild(Gameplay);
    SetLevel(ResourceLoader.Load<PackedScene>(firstlevelpath));
    if(instance == null) instance = this;
    else GD.PushError("bad bad bad bad engine is not unique");
  }

  public void SetLevel(PackedScene s){
    GD.Print("Setting level");
    if(currentLevel != null){
      currentLevel.Unload();
      Gameplay.RemoveChild(currentLevel);
      currentLevel.QueueFree();
    }
    var st = s.Instantiate();
    currentLevel = st as Level;
    GD.Print(st.GetType().ToString());
    Gameplay.AddChild(st);
  }
}
