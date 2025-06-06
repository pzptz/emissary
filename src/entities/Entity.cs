using Godot;
using System;
using System.Collections.Generic;
using Wax.Col;

public partial class Entity : Node2D, ICollidable{
  public Level Level;
  public bool collidable {get;set;}=true;
  public FloatRect collider;
  public List<Component> _components = new();
  public List<Component> _toAdd = new();
  public List<Component> _toRemove = new();
  public virtual FloatRect gcolliderbounds=>new FloatRect(collider.x+wpos.X,collider.y+wpos.Y,collider.w,collider.h);
  public virtual Vector2 wpos{
    get=>GlobalPosition/Main.GLOBSCALE;
    set=>GlobalPosition=value*Main.GLOBSCALE;
  }
  public virtual void Update(float dt){
    foreach(Component c in _toAdd){
      _components.Add(c);
      c.Added();
      Level.Tracker.Add(c);
    }
    _toAdd.Clear();
    foreach(Component c in _components) c.Update(dt);
    foreach(Component c in _toRemove){
      _components.Remove(c);
      Level.Tracker.Remove(c);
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
      Level.Tracker.Remove(c);
    }
  }
  public override void _ExitTree(){
	  RemoveSelf();
	  base._ExitTree();
  }
  public virtual void RemoveSelf(){
	  if(Level!=null) Level.Remove(this);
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
    return CollisionOracle.Check(this,e);
  }
  public virtual bool CheckCollisionAt(Entity e, Vector2 at){
    Vector2 pos = wpos;
    wpos = at;
    bool res = CollisionOracle.Check(this,e);
    wpos = pos;
    return res;
  }

  public List<ICheck> tocheck = new();
  public virtual bool collideFr(FloatRect f){
    if(tocheck == null || tocheck.Count ==0) return true;
    //GD.Print("here");
    var f2 = f._translate(-Position);
    foreach(var c in tocheck){
      if(c.Check(f2)) return true;
    }
    return false;
  }
  void addCollidersAtInit(List<CollisionShape2D> colliders, Node n){
    foreach(Node c in n.GetChildren()){
      if(c is CollisionShape2D cl){
        colliders.Add(cl);
      }
      addCollidersAtInit(colliders, c);
    }
  }
  public override void _Ready(){
    base._Ready();
    List<CollisionShape2D> colliders = new();
    addCollidersAtInit(colliders, this);
    //GD.Print("starting new");
    if(colliders.Count !=0){
      Transform2D inv = GetGlobalTransform().AffineInverse();
      foreach(var cl in colliders){
        Transform2D toloc = new Transform2D(
          new Vector2(GlobalTransform.Scale.X/Main.GLOBSCALE,0),
          new Vector2(0, GlobalTransform.Scale.Y/Main.GLOBSCALE),
          Vector2.Zero
        )*inv*cl.GetGlobalTransform();
        if(cl.Shape is RectangleShape2D rect){
          Vector2 center = toloc.Origin;
          Vector2 halfsize = rect.Size*toloc.Scale/2;
          tocheck.Add(FloatRect.fromCorners(center-halfsize,center+halfsize));
          // GD.Print($"Rectangle: {rect.Size} {toloc.Scale} {toloc.Origin} {
          //   FloatRect.fromCorners(center-halfsize,center+halfsize)
          // }");
        }
        if(cl.Shape is CircleShape2D circ){
          Vector2 center = toloc.Origin;
          if(toloc.Scale.X!=toloc.Scale.Y) GD.PushError("We do not currently support ellipse colliders");
          else tocheck.Add(new Circle(center,toloc.Scale.X*circ.Radius));
        }
        cl.QueueFree();
      }
    }
    if(tocheck.Count == 0) tocheck = null;
    else{
      collider = FloatRect.bound(tocheck);
    }

  }

}
