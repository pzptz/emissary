using Godot;
using System;
using System.Collections.Generic;

public partial class Level : Node2D{
  SortedSet<Entity> entities = new();
  Tracker Tracker = new();
  public override void _Ready(){
    base._Ready();
    foreach(Node n in GetChildren()){
      if(n is Entity e){
        Add(e);
      }
    }
    foreach(Entity e in entities) e.Awake();
  }
  public void Add(Entity e){
    entities.Add(e);
    Tracker.Add(e);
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
    //GD.Print($"{delta} {Inputs.hfacing}");
  }

}
