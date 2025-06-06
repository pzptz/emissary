using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using Wax.Col;

[Tracked]
public partial class Solid : Entity{
  [Export]
  Vector2 size;
  Vector2 movementFrac = Vector2.Zero;
  public virtual Vector2 baseSize => Vector2.One*8;
  public Vector2 liftspeed;
  public override void _EnterTree(){
	  base._EnterTree();
	  collider = new FloatRect(Vector2.Zero,(GlobalTransform.Scale*baseSize/Main.GLOBSCALE).Round());
	  //GD.Print($"Solid collider: {collider} Position:{GlobalPosition}");
  }
  public int liftspeedgrace = 0;
  public override void Update(float dt)
  {
    base.Update(dt);
    if(liftspeedgrace>0 && --liftspeedgrace == 0){
      //GD.Print($"Voiding liftspeed formerly {liftspeed}");
      liftspeed = Vector2.Zero;
    }
  }



  public virtual void Move(Vector2 amount){
    MoveH(amount.X);
    MoveV(amount.Y);
  }
  public virtual void Move(Vector2 amount, float dt, bool useLast){
    liftspeed = dt==0?liftspeed:(
      useLast?Util.MaxMagn(liftspeed,amount/dt):amount/dt
    );
    liftspeedgrace = 2;
    Move(amount);
  }
  public virtual void MoveTo(Vector2 loc, float dt, bool useLast = false){
    Vector2 dif = loc-(wpos+movementFrac);
    Move(dif, dt, useLast);
  }
  public virtual void MoveH(float amount){
    movementFrac.X+=amount;
    int amm =(int)Mathf.Round(movementFrac.X);
    if(amm != 0)MoveH(amm);
  }
  public bool hasRider<T>() where T:Actor{
    foreach(T a in Level.Tracker.GetEntities<T>()){
      if(a.IsRiding(this)) return true;
    }
    return false;
  }
  public virtual void MoveH(int amount){
    int dir = Math.Sign(amount);
    Vector2 pos = wpos.Round();
    foreach(Actor a in Level.Tracker.GetEntities<Actor>()){
      if(a.IsRiding(this)){
        a.MoveH(amount);
        a.giveLiftspeed(liftspeed);
      }
    }
    for(int i=0; i!=amount; i+=dir){
      wpos+=new Vector2(dir,0);
      movementFrac.X-=dir;
      foreach(Actor a in Level.col.CheckCollideAll<Actor>(this)){
        //GD.Print("Moving actor "+a.ToString());
        collidable = false;
        a.MoveH(dir, a.hsquish, this);
        a.giveLiftspeed(liftspeed);
        collidable = true;
      };
    }
  }
  public virtual void MoveV(float amount){
    movementFrac.Y+=amount;
    int amm = (int)Mathf.Round(movementFrac.Y);
    if(amm!=0)MoveV(amm);
  }
  public virtual void MoveV(int amount){
    int dir = Math.Sign(amount);
    Vector2 pos = wpos.Round();
    List<Actor> riders = new();
    foreach(Actor a in Level.Tracker.GetEntities<Actor>()){
      if(a.IsRiding(this)) riders.Add(a);
    }
    collidable = false;
    for(int i=0; i!=amount; i+=dir){
      movementFrac.Y-=dir;
      wpos+=new Vector2(0,dir);
      foreach(Actor a in riders.ToList()){
        if(dir==-1?a.MoveV(dir,a.vsquish,this):a.MoveV(dir)){
          riders.Remove(a);
        }
        a.giveLiftspeed(liftspeed);
      }
      foreach(Actor a in Level.col.CheckCollideAll<Actor>(this)){
        a.MoveV(dir, a.vsquish, this);
        a.giveLiftspeed(liftspeed);
      };
    }
    collidable = true;
  }
}
