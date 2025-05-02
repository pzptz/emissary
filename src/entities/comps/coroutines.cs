using System;
using System.Collections;
using System.Collections.Generic;
using Godot;

public class Coroutine:Component{
  public float rtime = 0;
  IEnumerator<float?> action;
  bool alwaysBreak;
  public Coroutine(IEnumerator<float?> action, bool alwaysBreak = true){
    this.action = action;
    this.alwaysBreak = alwaysBreak;
  }
  public override void Update(float dt){
    rtime-=dt;
    while(rtime<0){
      if(!action.MoveNext()){
        entity.Remove(this);
        return;
      }
      float? res = action.Current;
      rtime+=res??0;
      if(alwaysBreak || res == null){
        if(res == null)rtime = 0; 
        return;
      };
    }
  }
}