using Godot;
using System;

[Tracked]
public partial class LevelTransition : Entity {

  // Give LevelTransition collision
  public virtual Vector2 baseSize => Vector2.One*8;
  public override void _EnterTree(){
  	base._EnterTree();
  	collider = new FloatRect(Vector2.Zero,(GlobalTransform.Scale*baseSize).Round());
  	GD.Print($"LevelTransition collider: {collider} Position:{GlobalPosition}");
  }

  // Corresponding LevelTransition pair
  [Export] string nextLevelPath;
  [Export] LevelTransition nextLevelTransition;
  [Export] Vector2 relSpawnpoint;

  PackedScene preloadNextLevel;
  Vector2 preloadSpawnpoint;

  public static PackedScene nextLevel;
  public static Vector2? nextSpawnpoint;

  public override void _Ready() {
	  if (nextLevelPath == null) {
		  GD.PrintErr("LevelTransition does not have nextLevelPath.");
	  }
	  preloadNextLevel = ResourceLoader.Load<PackedScene>(nextLevelPath);
	  preloadSpawnpoint = nextLevelTransition.Position + relSpawnpoint;
  }

  public override void CollisionCallback(Entity e){
	  base.CollisionCallback(e);

	  if (e is Player) {
		  nextLevel = preloadNextLevel;
	    nextSpawnpoint = preloadSpawnpoint;
	  }
  }
}
