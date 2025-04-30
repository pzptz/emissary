using Godot;
using System;
using System.Collections.Generic;

public partial class Entity : Node2D{
  public Level Level;
  public bool collidable=true;
  public FloatRect collider;
  public List<Component> _components = new();
  public List<Component> _toAdd = new();
  public List<Component> _toRemove = new();
  public virtual FloatRect gcolliderbounds=>new FloatRect(collider.x+GlobalPosition.X,collider.y+GlobalPosition.Y,collider.w,collider.h);
  public virtual Vector2 wpos{
    get=>GlobalPosition;
    set=>GlobalPosition = value;
  }
  public virtual void Update(float dt){
    foreach(Component c in _toAdd){
      _components.Add(c);
    }
    _toAdd.Clear();
    foreach(Component c in _components) c.Update(dt);
    foreach(Component c in _toRemove){
      _components.Remove(c);
    }
    _toRemove.Clear();
  }
  public virtual void Added(Level l){
	  Level = l;
  }
  public virtual void Awake(){}
  public virtual void Removed(Level l){
	  if(Level == l) Level = null;
    foreach(Component c in _components){
      c.EntityRemoved(this);
    }
  }
  public override void _ExitTree(){
	  RemoveSelf();
	  base._ExitTree();
  }
  public virtual void RemoveSelf(){
	  if(Level!=null) Level.Remove(this);
  }
  public virtual void CollisionCallback(Entity e){
  }
  public void Add(Component c){
    _toAdd.Add(c);
    c.entity = this;
  }
  public void Remove(Component c){
    _toRemove.Add(c);
  }
  public override string ToString()
  {
    return this.GetType().ToString();
  }
  public virtual bool CheckCollision(Entity e){
    return gcolliderbounds.CollideFr(e.gcolliderbounds);
  }
  public virtual bool CheckCollisionAt(Entity e, Vector2 at){
    Vector2 pos = wpos;
    wpos = at;
    bool res = CheckCollision(e);
    wpos = pos;
    return res;
  }
}
