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
  PackedScene pauseMenuScene;
  
  [Export]
  private Godot.Collections.Array<PackedScene> levels = [];
  private int teleportedLevelIndex = 0;
  Node2D Gameplay;
  [Export] PackedScene transitionScreenScene;
  TransitionScreen transitionScreen;
  public static float GLOBSCALE { get; private set; } = 4;

  Level currentLevel = null;
  public static Main instance;
  private Control pauseMenu;
  private bool isPaused = false;
  
  // Add a lock to prevent race conditions
  private static readonly object instanceLock = new object();

public override async void _Ready()
{
    // Set the singleton instance
    instance = this;
    GD.Print("Main instance initialized");
    
    base._Ready();
    
    lock (instanceLock)
    {
      if (instance != null && IsInstanceValid(instance) && instance != this)
      {
        GD.Print("Engine already exists, removing duplicate");
        QueueFree();
        return;
      }
      
      instance = this;
    }
    
    ProcessMode = ProcessModeEnum.Always;
    
    Node dialogic = GetNode("/root/Dialogic");
    if (dialogic != null)
    {
      GodotObject dialogicVariables = (GodotObject)dialogic.Get("VAR");
      dialogicVariables.Call("set_variable", "talked_to_anna", false);
    }
    else
    {
      GD.PrintErr("bad bad bad bad Dialogic not found");
    }
    
    Gameplay = new Node2D();
    Gameplay.Name = "Gameplay";
    Gameplay.Scale = new Vector2(GLOBSCALE, GLOBSCALE);
    Gameplay.ProcessMode = ProcessModeEnum.Pausable;
    AddChild(Gameplay);

    transitionScreen = transitionScreenScene.Instantiate() as TransitionScreen;
    AddChild(transitionScreen);
    
    // Add SaveManager node
    var saveManager = new SaveManager();
    saveManager.Name = "SaveManager";
    AddChild(saveManager);
    
    // Add NotificationManager for save/load messages
    var notificationManager = new NotificationManager();
    notificationManager.Name = "NotificationManager";
    AddChild(notificationManager);

    // Check if we're loading from save (either SaveLoader or LevelTransition)
    if (SaveLoader.ShouldLoadSave())
    {
        GD.Print("Main._Ready: Loading from SaveLoader");
        GD.Print($"Saved player position: {SaveLoader.GetSavedPosition()}");
        await SetLevel(firstlevel);
    }
    else if (LevelTransition.nextLevel != null)
    {
        // Loading a specific level (from save file)
        GD.Print("Main._Ready: Loading specific level from save");
        await SetLevel(LevelTransition.nextLevel);
        // Clear it so it doesn't interfere with normal transitions
        LevelTransition.nextLevel = null;
    }
    else
    {
        // Normal game start
        GD.Print("Main._Ready: Normal game start");
        LevelTransition.nextSpawnpointName = firstspawnpointname;
        await SetLevel(firstlevel);
    }

    // Create a CanvasLayer for UI elements
    var uiLayer = new CanvasLayer();
    uiLayer.Name = "UILayer";
    uiLayer.ProcessMode = ProcessModeEnum.Always;
    AddChild(uiLayer);
    
    // Load pause menu if not set in editor
    if (pauseMenuScene == null)
    {
        pauseMenuScene = GD.Load<PackedScene>("res://src/ui/pause_menu.tscn");
    }
    
    if (pauseMenuScene != null && pauseMenu == null)
    {
        pauseMenu = pauseMenuScene.Instantiate<Control>();
        pauseMenu.ProcessMode = Node.ProcessModeEnum.WhenPaused;
        pauseMenu.Visible = false; // Start hidden
        uiLayer.AddChild(pauseMenu);
    }
    else if (pauseMenuScene == null)
    {
        GD.PrintErr("PauseMenu scene not found!");
    }
  }

  public override void _ExitTree()
  {
    lock (instanceLock)
    {
      if (instance == this)
      {
        instance = null;
      }
    }
  }

  public override void _UnhandledInput(InputEvent @event)
  {
    if (@event.IsActionPressed("ui_cancel"))
    {
      TogglePause();
      GetViewport().SetInputAsHandled();
    }
  }

  private void TogglePause()
  {
    SetPaused(!isPaused);
  }

  public void SetPaused(bool paused)
  {
    isPaused = paused;
    
    if (pauseMenu != null)
    {
      GetTree().Paused = isPaused;
      pauseMenu.Visible = isPaused;

      if (isPaused)
      {
        GD.Print("Game paused");
        AudioManager.PlaySfx("click.wav");  // change to pause later
      }
      else
      {
        GD.Print("Game resumed");
        AudioManager.PlaySfx("click.wav");
      }
    }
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
