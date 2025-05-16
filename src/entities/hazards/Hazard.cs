using Godot;
using System;
using Wax.Col;

[Tracked]
public partial class Hazard : Entity, IPlayerCollider
{
  public override void _EnterTree(){
	  base._EnterTree();
  }
  public void onPlayer(Player p){
    p.Die();
    return;
  }
}
