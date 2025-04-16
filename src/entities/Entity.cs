using Godot;
using System;

public partial class Entity : Node2D{
  Level Level;
  public virtual void Update(float dt){}
  public virtual void Added(Level l){
    this.Level = l;
  }
  public virtual void Awake(){}
  public virtual void Removed(Level l){
    if(Level == l) Level = null;
  }
  public override void _ExitTree(){
    RemoveSelf();
    base._ExitTree();
  }
  public virtual void RemoveSelf(){
    if(Level!=null) Level.Remove(this);
  }

}
