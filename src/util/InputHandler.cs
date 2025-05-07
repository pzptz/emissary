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
  public static Key JUMP_KEY = Key.D;
  public static Key ROLL_KEY = Key.S;
  public static Key GRAPPLE_KEY = Key.A;
  public static Key UP_KEY = Key.Up;
  public static Key DOWN_KEY = Key.Down;
  public static Key LEFT_KEY = Key.Left;
  public static Key RIGHT_KEY = Key.Right;

  public static VButton jump = new(JUMP_KEY);
  public static VButton roll = new(ROLL_KEY);
  public static VButton grapple = new(GRAPPLE_KEY);
  public static VButton up = new(UP_KEY);
  public static VButton down = new(DOWN_KEY);
  public static VButton left = new(LEFT_KEY);
  public static VButton right = new(RIGHT_KEY);

  public static void SetButtons(){
    jump = new(JUMP_KEY);
    roll = new(ROLL_KEY);
    grapple = new(GRAPPLE_KEY);
    up = new(UP_KEY);
    down = new(DOWN_KEY);
    left = new(LEFT_KEY);
    right = new(RIGHT_KEY); 
  }

  public static  void Update(){
    jump.Update(); roll.Update(); grapple.Update();
    up.Update(); down.Update(); left.Update(); right.Update();
  }
  public static int hfacing=>right.val-left.val;
  public static int vfacing=>down.val-up.val;
}
