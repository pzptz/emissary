using Godot;
using System;

[Tracked]
public partial class Solid : Entity{
  [Export]
  Vector2 size;
  Vector2 movementFrac = Vector2.Zero;
  public virtual Vector2 baseSize => Vector2.One*8;
  public override void _EnterTree(){
    base._EnterTree();
    collider = new FloatRect(Vector2.Zero,(GlobalTransform.Scale*baseSize).Round());
    GD.Print($"Solid collider: {collider} Position:{GlobalPosition}");
  }

}
