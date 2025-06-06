


using System;

[Tracked]
public class RespawnAction:Component{
  Action onDie;
  Action onRespawn;
  public RespawnAction(Action onRespawn, Action onDie=null){
    this.onDie = onDie;
    this.onRespawn = onRespawn;
  }
  public void act(bool respawning){
    if(!respawning && onDie!=null) onDie();
    if(respawning &&onRespawn!=null) onRespawn();
  }
}