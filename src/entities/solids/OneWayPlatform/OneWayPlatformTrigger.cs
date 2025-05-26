using Godot;
using System;

public partial class OneWayPlatformTrigger : Entity, IPlayerCollider {
  [Export] public Godot.Collections.Array<OneWayPlatform> platforms = []; 
  
  public void onPlayer(Player e)
  {
    foreach (OneWayPlatform platform in platforms)
    {
      platform.StartMoveRoutine();
    }
  }
}
