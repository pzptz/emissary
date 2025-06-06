


using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Wax.Col;
public class CollisionOracle{
  Level Level;
  public CollisionOracle(Level l){
    Level = l;
  }
  public static bool CheckFine(ICollidable a, ICollidable b){
    if(a==b) return false;
    return a.collideFr(a.gcolliderbounds) && b.collideFr(a.gcolliderbounds);
  }
  public static bool Check(ICollidable a, ICollidable b){
    return b.collidable && a.gcolliderbounds.CollideFr(b.gcolliderbounds) && CheckFine(a,b);
  }
  public T CheckCollideFirst<T>(ICollidable e) where T:ICollidable{
    FloatRect c = e.gcolliderbounds;
    foreach(T s in Level.Tracker.GetEntities<T>()){
      if(s.collidable && s.gcolliderbounds.CollideFr(c) && CheckFine(e,s)) return s;
    }
    return default(T);
  }
  public T CheckCollideFirst<T>(Entity e, Vector2 at) where T:ICollidable{
    Vector2 old = e.wpos;;
    e.wpos=at;
    T res = CheckCollideFirst<T>(e);
    e.wpos = old;
    return res;
  }
  public IEnumerable<T> CheckCollideAll<T>(ICollidable e) where T:ICollidable{
    FloatRect c = e.gcolliderbounds;
    foreach(T s in Level.Tracker.GetEntities<T>()){
      if(s.collidable && s.gcolliderbounds.CollideFr(c) && CheckFine(e,s)) yield return s;
    }
    yield break;
  }
  public List<T> CheckCollideAll<T>(Entity e, Vector2 at) where T:ICollidable{
    Vector2 old = e.wpos;
    e.wpos=at;
    List<T> res = CheckCollideAll<T>(e).ToList();
    e.wpos = old;
    return res;
  }
  public bool CheckCollideOutside<T>(Entity e, Vector2 offset) where T:ICollidable{
    return CheckCollideFirst<T>(e) == null && CheckCollideFirst<T>(e,e.wpos+offset) != null;
  }

  // Calls CollisionCallback on all collided entities
  // public void CollideCB<T>(Entity e) where T:Entity{
  //   float x=e.wpos.X+e.collider.x;
  //   float y=e.wpos.Y+e.collider.y;
  //   float w=e.collider.w;
  //   float h=e.collider.h;
  //   foreach(T s in Level.Tracker.GetEntities<T>()){
  //     if(s.collidable && s.gcolliderbounds.CollideExRect(x,y,w,h)) {
  //       s.CollisionCallback(e);
  //     }
  //   }
  // }
}

public interface ICollidable{
  public FloatRect gcolliderbounds {get;}
  //Fine-grained collision
  public bool collideFr(FloatRect f);
  public bool collidable {get;}
}
