using Godot;
using System;

[Tracked]
public partial class LevelTransition : Solid {
  [Export] string nextLevelPath;
  PackedScene nextLevel;

  public override void _Ready() {
    if (nextLevelPath == null) {
      GD.PrintErr("LevelTransition does not have nextLevelPath.");
    }
    nextLevel = ResourceLoader.Load<PackedScene>(nextLevelPath);
  }

  public override void CollisionCallback(Entity e){
    base.CollisionCallback(e);
    GD.Print("Collision detected");
    if (e is Player) {
      GetTree().ChangeSceneToPacked(nextLevel);
    }
  }
}
