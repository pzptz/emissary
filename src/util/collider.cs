


using System.Linq;
using Godot;

public class CollisionOracle{
  Level Level;
  public CollisionOracle(Level l){
    Level = l;
  }
  public T CollideFirst<T>(Entity e) where T:Entity{
    float x=e.GlobalPosition.X+e.collider.x;
    float y=e.GlobalPosition.Y+e.collider.y;
    float w=e.collider.w;
    float h=e.collider.h;
    foreach(T s in Level.Tracker.GetEntities<T>()){
      if(s.collidable && s.gcolliderbounds.CollideExRect(x,y,w,h)) return s;
    }
    return null;
  }
  public T CollideFirst<T>(Entity e, Vector2 at) where T:Entity{
    Vector2 old = e.GlobalPosition;;
    e.GlobalPosition=at;
    T res  =CollideFirst<T>(e);
    e.GlobalPosition = old;
    return res;
  }
  public bool CollideOutside<T>(Entity e, Vector2 offset) where T:Entity{
    return CollideFirst<T>(e) == null && CollideFirst<T>(e,e.GlobalPosition+offset) != null;
  }

}