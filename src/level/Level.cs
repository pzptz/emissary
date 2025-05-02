using Godot;
using System;
using System.Collections.Generic;

public partial class Level : Node2D{
  List<Entity> entities = new();
  public Tracker Tracker = new();
  public CollisionOracle col;
  public AudioManager audioManager;

  public override void _Ready(){
    col = new CollisionOracle(this);
    base._Ready();
    foreach(Node n in GetChildren()){
      // GD.Print($"{n.GetType()}");
      if(n is Entity e){
        Add(e);
      }
    }
    foreach(Entity e in entities) e.Awake();
    // Audio playback
    audioManager = new AudioManager();
    AddChild(audioManager);
    audioManager.PlayMusic("test.wav", true);
  }

  public void Add(Entity e){
    // GD.Print($"Adding {e.GetType()}");
    entities.Add(e);
    // GD.Print($"here2 {e.GetType()}");
    Tracker.Add(e);
    // GD.Print($"here3 {e.GetType()}");
    e.Added(this);
  }

  public void Remove(Entity e){
    entities.Remove(e);
    Tracker.Remove(e);
    e.Removed(this);
  }

  public override void _Process(double delta){
    base._Process(delta);
    Inputs.Update();

    foreach(Entity e in entities){
      e.Update((float) delta);
    }

    // Transition to another level, if there is one indicated by LevelTransition
    if (LevelTransition.nextLevel != null) {
      GetTree().ChangeSceneToPacked(LevelTransition.nextLevel);
      LevelTransition.nextLevel = null;
    }
  }

  public override void _ExitTree(){
    foreach(Entity e in entities) Remove(e);
    base._ExitTree();
  }
}
