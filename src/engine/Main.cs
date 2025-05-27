using Godot;
using System;
using System.Collections;
using System.Threading.Tasks;

public partial class Main : Node2D
{
  [Export]
  PackedScene firstlevel = null;
  [Export]
  string firstspawnpointname = "";
  [Export]
  private Godot.Collections.Array<PackedScene> levels = [];
  private int teleportedLevelIndex = 0;
  Node2D Gameplay;
  [Export] PackedScene transitionScreenScene;
  TransitionScreen transitionScreen;
  public static float GLOBSCALE { get; private set; } = 4;

  Level currentLevel = null;
  public static Main instance;
  public override void _Ready()
  {
    base._Ready();
    Gameplay = new Node2D();
    Gameplay.Name = "Gameplay";
    Gameplay.Scale = new Vector2(GLOBSCALE, GLOBSCALE); // Apply 4x scale here
    AddChild(Gameplay);

    transitionScreen = transitionScreenScene.Instantiate() as TransitionScreen;
    AddChild(transitionScreen);
    LevelTransition.nextSpawnpointName = firstspawnpointname;
    SetLevel(firstlevel);

    if (instance == null) instance = this;
    else GD.PushError("bad bad bad bad engine is not unique");

    AudioManager.PlayMusic("test.wav", true);
  }
  
  public override void _Process(double delta) {
    if (Inputs.debug_teleport.ConsumeBuffer()) {
      // Note: This is for developer use only! Teleporting recklessly may result in
      // skipping triggers and ending up with flags set incorrectly, creating behavior
      // that would be impossible to encounter in the proccess of normal gameplay.
      // use responsibly!

      // Debug teleport
      LevelTransition.nextLevel = levels[teleportedLevelIndex];
      // LevelTransition.nextSpawnpointName = 
      teleportedLevelIndex++;
      teleportedLevelIndex %= levels.Count;
    }
  }

  public async Task SetLevel(PackedScene s)
  {
    if (currentLevel != null)
    {
      currentLevel.Unload();
      Gameplay.RemoveChild(currentLevel);
      currentLevel.QueueFree();
    }

    transitionScreen.Transition();
    await ToSignal(transitionScreen, TransitionScreen.SignalName.OnTransitionFinished);

    var st = s.Instantiate();
    currentLevel = st as Level;
    GD.Print(st.GetType().ToString());
    Gameplay.AddChild(st);
  }
}
