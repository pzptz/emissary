using Godot;
using System;
using System.Collections;
using System.Collections.Generic;

public partial class FallingBlock : Solid{
  int x = 1+1;
  public bool triggered;
  [Export]
  float maxspeed=130;
  [Export]
  float gravity = 200;
  Vector2 ipos;
  Coroutine sequence;
  public override void Awake() {
    base.Awake();
    Add(sequence = new Coroutine(Sequence()));
    ipos = wpos;
    Add(new RespawnAction(()=>{
      Remove(sequence);
      wpos = ipos;
      triggered = false;
      Add(sequence = new Coroutine(Sequence()));
    }));
  }
  IEnumerator<float?> Sequence(){
    float speed;
    bool first = true;
    bool wasFalling = false;
    while(!hasRider<Player>() && !triggered){
      yield return null;
    }
    triggered = true;
    AudioManager.PlaySfx("fall_trigger.wav");
    yield return 0.25f;
    trying:
      yield return null;
      if(Level.col.CheckCollideFirst<Solid>(this, wpos+Vector2.Down)== null){
        speed = 0;
        if(!first){
          yield return 0.1f;
          goto falling;
        }
      } else goto trying;
    falling:
      first = false;
      wasFalling = true;
      yield return null;
      speed = Util.approach(speed,maxspeed,gravity*Level.deltatime);
      liftspeed = speed*Vector2.Down;
      MoveV(speed*Level.deltatime);
      if(Level.col.CheckCollideFirst<Solid>(this,wpos+Vector2.Down) == null){
        goto falling;
      } else {
        if (wasFalling) {
          AudioManager.PlaySfx("fall_hit.wav");
          wasFalling = false;
        }
        goto trying;
      }
  }
  public override void MoveV(int amount){
    int dir = Math.Sign(amount);
    if(dir == 0) return;
    for(int i=0; i!=amount; i+=dir){
      if(Level.col.CheckCollideFirst<Solid>(this,wpos+new Vector2(0,dir))!=null) break;
      base.MoveV(dir);
    }
  }
}
