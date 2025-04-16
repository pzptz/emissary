using System;
using Godot;

public static class Util{
  public static float approach(float x, float target, float amount){
    int dir = Math.Sign(target-x);
    return dir*(target-x)<=amount?target:x+amount*dir;
  }
  public static float clamp(float x, float low, float high){
    return Mathf.Max(low, Mathf.Min(x,high));
  }
}