using Godot;
using System;

[Tracked]
public partial class Player : Actor{
  static FloatRect normalHitbox = new FloatRect(-4,-11,8,11);
  static FloatRect normalHurtbox = new FloatRect(-4,-11,8,9);
  float jumpControlTime = 0;
  float jumpControlSpeed = 0;
  float terminalVelocity = 160f;
  bool grounded;
  float retainSpeedTime=0.06f;
  float forceX = 0;
  int inputX=>forceX==0?Inputs.hfacing:Math.Sign(forceX);
  public override void _EnterTree(){
    base._EnterTree();
    collider = normalHitbox;
  }
  void normaljump(){
    GD.Print("jump");
    jumpControlTime = 0.2f;
    speed.Y = -105f;
    speed.X += inputX*40;
    jumpControlSpeed = speed.Y;
  }
  void wallJump(int side){
    Inputs.jump.ConsumeBuffer();
    jumpControlTime = 0.2f;
    speed.Y = -105f;
    speed.X = side*120f;
    jumpControlSpeed = speed.Y;
    if(Inputs.hfacing!=0) forceX = side*0.15f;
  }
  

  public override void Update(float dt){
    base.Update(dt);
    grounded = Level.col.CollideFirst<Solid>(this,wpos+Vector2.Down)!=null && speed.Y>=0;
    if(grounded){
      jumpControlTime = 0;
      if(Inputs.jump.ConsumeBuffer())normaljump();
    } else {
      if(Inputs.jump.hasBuffer){
        if(Level.col.CollideFirst<Solid>(this,wpos+new Vector2(1,0))!=null)wallJump(-1);
        if(Level.col.CollideFirst<Solid>(this,wpos+new Vector2(-1,0))!=null)wallJump(1);
      }
    }
    terminalVelocity = Util.approach(terminalVelocity,Inputs.vfacing == 1?240f:160f,300*dt);

    if(!grounded) speed.Y = Util.approach(speed.Y,terminalVelocity,900*dt*(Inputs.vfacing==-1?0.5f:1));
    if(jumpControlTime>0){
      jumpControlTime-=dt;
      if(Inputs.jump.held){
        speed.Y = Mathf.Min(speed.Y,jumpControlSpeed);
      } else {
        jumpControlTime=0;
      }
    }
    if(forceX!=0) forceX = Util.approach(forceX, 0, dt);
    
    float normalSpeed = grounded?90f:110f;
    float fac = Math.Sign(speed.X)==inputX && Math.Abs(speed.X)<normalSpeed?500f:1000f;
    if(!grounded) fac=2*fac/3;
    speed.X = Util.approach(speed.X,inputX*normalSpeed,fac*dt);
    if(speed.X!=0)GD.Print($"{speed.X} {speed.Y}");

    bool vsuc = MoveV(speed.Y*dt);
    bool hsuc = MoveH(speed.X*dt);
    if(vsuc||hsuc){
      if(retainSpeedTime>0)retainSpeedTime-=dt;
      else{
        if(vsuc){
          speed.Y=0;
          jumpControlTime=0;
        } 
        if(hsuc) speed.X=0;
      }
    } else {
      retainSpeedTime = 0.06f;
    }
  }

}
