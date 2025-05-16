using Godot;
using System;

[Tracked]
public partial class Actor : Entity{
  public Vector2 movementFrac = Vector2.Zero;
  public Vector2 speed = Vector2.Zero;
  public struct CollisionInfo{
    public Solid collides;
    public int target;
    public int amount;
    public int remaining=>target-amount;
    public Solid pusher;
    public CollisionInfo(Solid c, int t, int a, Solid p){
      collides = c; target = t; amount = a; pusher = p;
    }
  }
  public delegate void CollideCallback(CollisionInfo c); 
  public virtual bool Move(Vector2 amount, CollideCallback hcb = null, CollideCallback vcb = null){
    bool h = MoveH(amount.X, hcb);
    bool v = MoveV(amount.Y, vcb);
    return h||v;
  }
  public virtual bool MoveH(float amount, CollideCallback cb = null){
    movementFrac.X+=amount;
    int dif = (int)Mathf.Round(movementFrac.X);
    bool fail = dif!=0 && MoveH(dif,cb);
    if(!fail) movementFrac.X-=dif;
    else movementFrac.X = Util.clamp(movementFrac.X,-0.51f,0.51f);
    return fail;
  }
  public virtual bool MoveH(int amount, CollideCallback cb = null, Solid pusher = null){
    int dir = Math.Sign(amount);
    Vector2 pos = wpos.Round();
    for(int i=0; i!=amount; i+=dir){
      Solid hits = Level.col.CheckCollideFirst<Solid>(this,pos+new Vector2(i+dir,0));
      if(hits!=null){
        if(cb!=null)cb(new CollisionInfo(hits, amount, i, pusher));
        return true;
      }
      wpos+=new Vector2(dir,0);
    }
    return false;
  }
  public virtual bool MoveV(float amount, CollideCallback cb = null){
    movementFrac.Y+=amount;
    int dif = (int)Mathf.Round(movementFrac.Y);
    bool fail =  dif!=0 && MoveV(dif,cb);
    if(!fail) movementFrac.Y-=dif;
    else movementFrac.Y = Util.clamp(movementFrac.Y,-0.51f,0.51f);
    return fail;
  }
  public virtual bool MoveV(int amount, CollideCallback cb = null, Solid pusher = null){
    int dir = Math.Sign(amount);
    Vector2 pos = wpos.Round();
    for(int i=0; i!=amount; i+=dir){
      Solid hits = Level.col.CheckCollideFirst<Solid>(this,pos+new Vector2(0,i+dir));
      if(hits!=null){
        if(cb!=null){
          cb(new CollisionInfo(hits, amount, i, pusher));
        }
        return true;
      }
      wpos+=new Vector2(0,dir);
    }
    return false;
  }
  public virtual bool IsRiding(Solid s){
    return s.collidable && CheckCollisionAt(s,wpos+Vector2.Down);
  }
  public virtual void hsquish(CollisionInfo d){}
  public virtual void vsquish(CollisionInfo d){}
  public Vector2 liftspeed;
  float liftspeedTime;
  const float liftspeedMaxtime = 0.15f;
  public virtual void giveLiftspeed(Vector2 v){
    liftspeedTime=liftspeedMaxtime;
    liftspeed = v;
  }
  public override void Update(float dt)
  {
    foreach(IActorCollider ac in Level.Tracker.GetEntities<IActorCollider>()){
      ac.onActor(this);
    }
    base.Update(dt);
    if(liftspeedTime>0){
      liftspeedTime-=dt;
      if(liftspeedTime<=0) liftspeed = Vector2.Zero;
    }
  }

}
