using Godot;
using System;
using System.Collections.Generic;

public class VButton{
  int maxBuffer;
  int bufferTimer;
  public bool held;
  public int val=>held?1:0;
  bool[] keyPressed;
  List<Key> keys;
  public bool hasBuffer=>bufferTimer>0;
  public VButton(List<Key> keys, int bufferTimer = 5){
    this.keys = keys;
    maxBuffer = bufferTimer;
    keyPressed = new bool[keys.Count];
  }
  public VButton(Key k, int bufferTimer = 5):this(new List<Key>{k},bufferTimer){}
  public bool ConsumeBuffer(){
    if(bufferTimer>0){
      bufferTimer = 0;
      return true;
    }
    return false;
  }
  public bool IsHeld(){
    return held;
  }
  public void Update(){
    if(bufferTimer>0) bufferTimer--; 
    bool pbool = keyPressed.Length>0;
    for(int i=0; i<keyPressed.Length; i++){
      bool n = Input.IsKeyPressed(keys[i]);
      if(n && !keyPressed[i]) bufferTimer=maxBuffer;
      pbool &= keyPressed[i]=n;
    }
    held = pbool;
  }
}

public static class Inputs{

  public static VButton jump;
  public static VButton roll;
  public static VButton grapple;
  public static VButton up;
  public static VButton down;
  public static VButton left;
  public static VButton right;

  static Inputs() {
    SetButtons();
  }

  public static void SetButtons(){
    left = new((InputMap.ActionGetEvents("move_left")[0] as InputEventKey).PhysicalKeycode);
    right = new((InputMap.ActionGetEvents("move_right")[0] as InputEventKey).PhysicalKeycode);
    up = new((InputMap.ActionGetEvents("move_up")[0] as InputEventKey).PhysicalKeycode);
    down = new((InputMap.ActionGetEvents("move_down")[0] as InputEventKey).PhysicalKeycode);
    jump = new((InputMap.ActionGetEvents("jump")[0] as InputEventKey).PhysicalKeycode);
    roll = new((InputMap.ActionGetEvents("roll")[0] as InputEventKey).PhysicalKeycode);
    grapple = new((InputMap.ActionGetEvents("grapple")[0] as InputEventKey).PhysicalKeycode);
  }

  public static  void Update(){
    jump.Update(); roll.Update(); grapple.Update();
    up.Update(); down.Update(); left.Update(); right.Update();
  }
  public static int hfacing=>right.val-left.val;
  public static int vfacing=>down.val-up.val;
}
