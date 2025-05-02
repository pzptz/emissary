using Godot;
using System;
using System.Collections.Generic;

public partial class Level : Node2D{
  List<Entity> entities = new();
  List<Entity> toadd = new();
  HashSet<Entity> toremove = new();
  public Tracker Tracker = new();
  public CollisionOracle col;
  public AudioManager audioManager;
  public float deltatime=0;
  public override void _Ready(){
    GD.Print("Level starting");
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
    toadd.Add(e);
  }
  public void Remove(Entity e){
    toremove.Add(e);
    Tracker.Remove(e);
  }

  public override void _PhysicsProcess(double delta){
  	base._PhysicsProcess(delta);
    deltatime = (float)delta;
  	Inputs.Update();
  	if(toadd.Count>0){
      foreach(var e in toadd){ 
        entities.Add(e);
        Tracker.Add(e);
        e.Added(this);
      }
      toadd.Clear();
    }
  	foreach(Entity e in entities){
  	  e.Update(deltatime);
  	}
    if(toremove.Count>0){
      List<Entity> n = new();
      foreach(Entity e in entities){
        if(toremove.Contains(e)){
          e.Removed(this);
        } else {
          n.Add(e);
        }
      }
      entities = n;
      toremove.Clear();
    }

    // Transition to another level, if there is one indicated by LevelTransition
  	if (LevelTransition.nextLevel != null) {
  	  Main.instance.SetLevel(LevelTransition.nextLevel);
	    LevelTransition.nextLevel = null;
	  }
  }

  public override void _ExitTree(){
    foreach(Entity e in entities) Remove(e);
    base._ExitTree();
  }
  public void Unload(){

  }
}
