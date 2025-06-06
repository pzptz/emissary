



using System;
using System.Diagnostics;
using Godot;
using Wax.Col;
public partial class GrappleHook:Actor{
  Player p;
  Solid s=null;
  Vector2 _wpos;
  const float k = 300f;
  float len;
  float clen => (p.wpos-wpos).Length();
  const float maxflytime = 0.3f;
  float time;
  float nofallofftime = 0.1f;
  public override Vector2 wpos {
    get=>_wpos;
    set=>_wpos = value;
  }
  public GrappleHook(Player p, Vector2 dir){
    this.p = p;
    this.speed = dir;
    _wpos = p.wpos+Player.grappleOrigin;
    collider = new FloatRect(-1,-1,2,2);
    time = maxflytime;
  }
  public override void Update(float dt){
    base.Update(dt);
    if(s == null) {
      Move(speed*dt, hit,hit);
      if(nofallofftime>0){
        nofallofftime-=dt;
      } else {
        Vector2 friction = -speed.Normalized();
        speed+=friction*600*dt;
        if(speed.Y<200)speed.Y+=200*dt;
      }
      if((time = time-dt)<=0 && s == null){
        p.grappleFails();
      }
    }
  }
  void hit(CollisionInfo c){
    s = c.collides;
    if(s is FallingBlock f){
      f.triggered = true;
      GD.Print($"triggered {f}");
    }
    collidable = false;
    p.grappleLands();
    len = clen;
  }
  public Vector2 getImpul(){
    if(clen<len*0.7 || clen>len*1.5){
      //GD.Print($"{clen} {len}");
      p.grappleFails();
    } 
    if(clen<len){
      return Vector2.Zero;
    } 
    float o = clen-len;
    Vector2 v  =(p.wpos-wpos).Normalized();
   // float fac = -10*Mathf.Sign(v.Dot(p.speed));
    return v*k*o;//+v*fac;
  }
  public Vector2 getAbsl(){
    Vector2 d = wpos-p.wpos;
    if(clen<=len*1.03 || d.Dot(p.speed)>=0) return p.speed;
    return p.speed-d*(d.Dot(p.speed)/d.LengthSquared());  
  }
  public Vector2 getGravDir(){
    Vector2 d = (wpos-p.wpos).Normalized();
    if(d.Y>0 || clen<=len*0.9) return Vector2.Down;
    Vector2 f =  new Vector2(-d.Y*Mathf.Sign(d.X),Mathf.Abs(d.X))*Mathf.Abs(d.X);
    //GD.Print(f);
    return f;
  }
  public Vector2 getForcexDir(int sign){
    Vector2 d = (wpos-p.wpos).Normalized().Rotated(Mathf.Pi/2);
    float fac = d.X*sign;
    return d*fac;
  }
  public override bool MoveH(int amount, CollideCallback cb = null, Solid pusher = null){
    if(s!=null){
      _wpos+=new Vector2(amount,0);
      return false;
    }
    return base.MoveH(amount, cb, pusher);
  }
  public override bool IsRiding(Solid s){
    return s==this.s;
  }
  public override bool MoveV(int amount, CollideCallback cb = null, Solid pusher = null){
    if(s!=null){
      _wpos+=new Vector2(0,amount);
      return false;
    }
    return base.MoveV(amount, cb, pusher);
  } 
}