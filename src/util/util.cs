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
  public static Vector2 Max(Vector2 a, Vector2 b){
    return new Vector2(Mathf.Max(a.X,b.X),Mathf.Max(a.Y,b.Y));
  }
  public static float MaxMagn(float a, float b){
    return Mathf.Abs(a)>Mathf.Abs(b)?a:b;
  }
  public static Vector2 MaxMagn(Vector2 a, Vector2 b){
    return new Vector2(MaxMagn(a.X,b.X),MaxMagn(a.Y,b.Y));
  }
  public static T Write<T>(T o){
    GD.Print(o);
    return o;
  }
}