using Godot;
using System;

public partial class Entity : Node2D{
  public Level Level;
  public bool collidable=true;
  public FloatRect collider;
  public virtual FloatRect gcolliderbounds=>new FloatRect(collider.x+GlobalPosition.X,collider.y+GlobalPosition.Y,collider.w,collider.h);
  public virtual Vector2 wpos{
	get=>GlobalPosition;
	set=>GlobalPosition = value;
  }
  public virtual void Update(float dt){}
  public virtual void Added(Level l){
	Level = l;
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
  public virtual void CollisionCallback(Entity e){


    GD.Print("Collision detected");
  }
}
