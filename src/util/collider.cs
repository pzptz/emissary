


using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Godot;

public class CollisionOracle{
  Level Level;
  public CollisionOracle(Level l){
    Level = l;
  }
  public T CheckCollideFirst<T>(Entity e) where T:Entity{
    float x=e.wpos.X+e.collider.x;
    float y=e.wpos.Y+e.collider.y;
    float w=e.collider.w;
    float h=e.collider.h;
    foreach(T s in Level.Tracker.GetEntities<T>()){
      if(s.collidable && s.gcolliderbounds.CollideExRect(x,y,w,h)) return s;
    }
    return null;
  }
  public T CheckCollideFirst<T>(Entity e, Vector2 at) where T:Entity{
    Vector2 old = e.wpos;;
    e.wpos=at;
    T res = CheckCollideFirst<T>(e);
    e.wpos = old;
    return res;
  }
  public IEnumerable<T> CheckCollideAll<T>(Entity e) where T:Entity{
    float x=e.wpos.X+e.collider.x;
    float y=e.wpos.Y+e.collider.y;
    float w=e.collider.w;
    float h=e.collider.h;
    foreach(T s in Level.Tracker.GetEntities<T>()){
      if(s.collidable && s.gcolliderbounds.CollideExRect(x,y,w,h)) yield return s;
    }
    yield break;
  }
  public List<T> CheckCollideAll<T>(Entity e, Vector2 at) where T:Entity{
    Vector2 old = e.wpos;
    e.wpos=at;
    List<T> res = CheckCollideAll<T>(e).ToList();
    e.wpos = old;
    return res;
  }
  public bool CheckCollideOutside<T>(Entity e, Vector2 offset) where T:Entity{
    return CheckCollideFirst<T>(e) == null && CheckCollideFirst<T>(e,e.wpos+offset) != null;
  }

  // Calls CollisionCallback on all collided entities
  public void CollideCB<T>(Entity e) where T:Entity{
    float x=e.wpos.X+e.collider.x;
    float y=e.wpos.Y+e.collider.y;
    float w=e.collider.w;
    float h=e.collider.h;
    foreach(T s in Level.Tracker.GetEntities<T>()){
      if(s.collidable && s.gcolliderbounds.CollideExRect(x,y,w,h)) {
        s.CollisionCallback(e);
      }
    }
  }
}