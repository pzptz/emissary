using Godot;
using System;
using System.Collections.Generic;
using Wax.Col;

public partial class Level : Node2D{
  List<Entity> entities = new();
  List<Entity> toadd = new();
  HashSet<Entity> toremove = new();
  public Tracker Tracker = new();
  public CollisionOracle col;
  public AudioManager audioManager;
  public float deltatime=0;
  public void RecursiveAdd(Node p){
    foreach(Node n in p.GetChildren()){
      // GD.Print($"{n.GetType()}");
      if(n is Entity e){
        Add(e);
      }
      RecursiveAdd(n);
    }
  }
  public override void _Ready(){
    GD.Print("Level starting");
    col = new CollisionOracle(this);
    base._Ready();
    RecursiveAdd(this);
    updateLists();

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

  void updateLists(){
    Inputs.Update();
  	if(toadd.Count>0){
      foreach(var e in toadd){ 
        entities.Add(e);
        Tracker.Add(e);
        e.Added(this);
      }
      foreach(var e in toadd){
        e.Awake();
      }
      toadd.Clear();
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
  }
  //bool teststop = false;
  public override void _PhysicsProcess(double delta){
  	base._PhysicsProcess(delta);
    deltatime = (float)delta;
    // if(teststop) return;
    // GD.Print("updating");
    // teststop = true;

  	foreach(Entity e in entities){
  	  e.Update(deltatime);
  	}
    updateLists();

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
