using Godot;
using System;

[Tracked]
public partial class Actor : Entity{
  Vector2 movementFrac = Vector2.Zero;
  public Vector2 speed = Vector2.Zero;
  public virtual bool Move(Vector2 amount){
    bool h = MoveH(amount.X);
    bool v = MoveV(amount.Y);
    return h||v;
  }
  public virtual bool MoveH(float amount){
    movementFrac.X+=amount;
    int dif = (int)Mathf.Round(movementFrac.X);
    bool fail = dif!=0 && MoveH(dif);
    movementFrac.X = Util.clamp(movementFrac.X,-0.51f,0.51f);
    return fail;
  }
  public virtual bool MoveH(int amount){
    int dir = Math.Sign(amount);
    Vector2 pos = wpos.Round();
    for(int i=0; i!=amount; i+=dir){
      if(Level.col.CheckCollideFirst<Solid>(this,pos+new Vector2(i+dir,0))!=null) return true;
      movementFrac.X-=dir;
      wpos+=new Vector2(dir,0);
    }
    return false;
  }
  public virtual bool MoveV(float amount){
    movementFrac.Y+=amount;
    int dif = (int)Mathf.Round(movementFrac.Y);
    bool fail =  dif!=0 && MoveV(dif);
    movementFrac.Y = Util.clamp(movementFrac.Y,-0.51f,0.51f);
    return fail;
  }
  public virtual bool MoveV(int amount){
    int dir = Math.Sign(amount);
    Vector2 pos = wpos.Round();
    for(int i=0; i!=amount; i+=dir){
      if(Level.col.CheckCollideFirst<Solid>(this,pos+new Vector2(0,i+dir))!=null) return true;
      movementFrac.Y-=dir;
      wpos+=new Vector2(0,dir);
    }
    return false;
  }
}
