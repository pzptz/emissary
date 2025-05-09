using Godot;
using System;
using Wax.Col;

[Tracked]
public partial class Hazard : Entity, IPlayerCollider
{
  [Export]
  Vector2 size;
  Vector2 movementFrac = Vector2.Zero;
  public virtual Vector2 baseSize => Vector2.One*8;
  public override void _EnterTree(){
	base._EnterTree();
	  collider = new FloatRect(Vector2.Zero,(GlobalTransform.Scale*baseSize/Main.GLOBSCALE).Round());
	  GD.Print($"Solid collider: {collider} Position:{wpos}");
  }
  public void onPlayer(Player p){
    p.Die();
    return;
  }
}
