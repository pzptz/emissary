


using System.Collections;
using System.Collections.Generic;
using Godot;

public partial class Toggler:Solid{
  [Export]
  public Vector2 dirvec;
  [Export]
  public float time;
  Vector2 pos1;
  Vector2 pos2;
  public override void _EnterTree()
  {
    base._EnterTree();
    pos1 = wpos;
    pos2 = wpos+dirvec;
    Add(new Coroutine(moveRoutine()));
  }
  public IEnumerator<float?> moveRoutine(){
    while(true){
      yield return 0.5f;
      //GD.Print("going");
      float at = 0;
      while(at != 1){
        at = Util.approach(at, 1, Level.deltatime/time);
        float fac = 1-Mathf.Cos(Mathf.Pi*at/2);
        MoveTo(pos2*fac+pos1*(1-fac),Level.deltatime, at==1);
        //GD.Print($"{at} {fac} {pos1} {pos2} {wpos}");
        yield return null;
      }
      //GD.Print("hit out");
      yield return 0.5f;
      //GD.Print("retruning");
      at = 0;
      while(at !=1){
        at = Util.approach(at, 1, Level.deltatime/time);
        float fac = 1-Mathf.Cos(Mathf.Pi*at/2);
        MoveTo(pos1*fac+pos2*(1-fac),Level.deltatime, at==1);
        yield return null;
      }
    }
  }
}
