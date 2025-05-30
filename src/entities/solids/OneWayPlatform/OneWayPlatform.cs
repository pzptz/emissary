using Godot;
using System;
using System.Collections;
using System.Collections.Generic;

public partial class OneWayPlatform : Solid
{
  [Export] public Vector2 dirvec;
  [Export] public float duration;
  [Export] public float delay;
  Vector2 pos1;
  Vector2 pos2;
  float at = 0;
  bool going = false;

  public override void _EnterTree()
  {
    base._EnterTree();
    pos1 = wpos;
    pos2 = wpos + dirvec;
  }

  public void StartMoveRoutine() {
    at = -delay / duration;
    going = true;
  }
  
  public override void Update(float dt) {
    base.Update(dt);

    if (going && at < 1) {
      at = Util.approach(at, 1, Level.deltatime / duration);
      float fac = 1 - Mathf.Cos(Mathf.Pi * Math.Max(at, 0) / 2);
      MoveTo(pos2 * fac + pos1 * (1 - fac), Level.deltatime, at == 1);
    }
  }
}
