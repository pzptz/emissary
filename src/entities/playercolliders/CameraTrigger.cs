using Godot;
using System;

public partial class CameraTrigger : Entity, IPlayerCollider{
  [Export]
  Vector2 offset=Vector2.Zero;
  [Export]
  float zoom=1;
  [Export]
  float time=0.5f;
  public static CameraTrigger last;
  public void onPlayer(Player p){
    if(this == last) return;
    p.SetCamera(offset, zoom*Vector2.One, time);
    last = this;
  }
}
