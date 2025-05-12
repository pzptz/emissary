using Godot;
using System;
using Wax.Col;

[Tracked]
public partial class LevelTransition : Entity, IPlayerCollider {

  // Corresponding LevelTransition pair
  [Export] string nextLevelPath;
  [Export] string spawnpointName;

 
  // Global variables: set not-null to transition to a new level, or set new spawnpoint
  public static PackedScene nextLevel;
  public static string nextSpawnpointName;

  PackedScene preloadNextLevel;   // Load potential next level behind the scenes

  // Give LevelTransition collision
  public virtual Vector2 baseSize => Vector2.One*8;

  public override void _EnterTree(){
  	base._EnterTree();
  	collider = new FloatRect(Vector2.Zero,(GlobalTransform.Scale*baseSize/Main.GLOBSCALE).Round());
  	//GD.Print($"LevelTransition collider: {collider} Position:{GlobalPosition}");
  }

  public override void _Ready() {
	  if (nextLevelPath == null) {
		  GD.PrintErr("LevelTransition does not have nextLevelPath.");
	  }
	  preloadNextLevel = ResourceLoader.Load<PackedScene>(nextLevelPath);
  }

  public void onPlayer(Player e){
    //GD.Print($"hit level trans to {nextLevelPath} with collider {}");
    nextSpawnpointName = spawnpointName;
    nextLevel = preloadNextLevel;
  }
}
