using Godot;
using System;

[Tracked]
public partial class Player : Actor{
  public override void Update(float dt){
    base.Update(dt);
    Position+=new Vector2(Inputs.hfacing,Inputs.vfacing)*dt*100f;
  }

}
