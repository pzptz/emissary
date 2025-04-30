



using Godot;

public partial class GrappleHook:Actor{
  Player p;
  Solid s=null;
  Vector2 _wpos;
  public override Vector2 wpos {
    get=>_wpos;
    set=>_wpos = value;
  }
  public GrappleHook(Player p, Vector2 dir){
    this.p = p;
    this.speed = dir;
    _wpos = p.wpos;
    collider = new FloatRect(-1,-1,2,2);
  }
  public override void Update(float dt){
    base.Update(dt);
    if(s == null) Move(speed*dt, hit,hit);
  }
  void hit(CollisionInfo c){
    s = c.collides;
    collidable = false;
  }
  public override bool MoveH(int amount, CollideCallback cb = null, Solid pusher = null){
    if(s!=null){
      //todo - drag player when grappled to moving block
    }
    return base.MoveV(amount, cb, pusher);
  }
  public override bool MoveV(int amount, CollideCallback cb = null, Solid pusher = null){
    if(s!=null){
      //todo - drag player when grappled to moving block
    }
    return base.MoveV(amount, cb, pusher);
  } 
}