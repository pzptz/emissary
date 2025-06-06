using Godot;
using System;
using Wax.Col;

public partial class TileSolid : Solid{
  TileMapLayer tg;
  
  FloatRect tilebounds{get{
      var tileGrid = tg = GetParent() as TileMapLayer;
      if (tileGrid == null) return new FloatRect(0,0,0,0);
      GD.Print($"tgpos: {tg.Position}");
      var r = tileGrid.GetUsedRect();
      return FloatRect.fromCorners(
        tileGrid.MapToLocal(r.Position-Vector2I.One)+tg.Position,
        tileGrid.MapToLocal(r.Position+r.Size+Vector2I.One)+tg.Position
      );
    }
  }
  public override bool collideFr(FloatRect f){
    if(tg==null) return false;
    //prevent issues when corners lie exactly on the tile grid
    var tlc = tg.LocalToMap(f.tlc-tg.Position+Vector2.One*0.1f);
    var brc = tg.LocalToMap(f.brc-tg.Position-Vector2.One*0.1f);
    for(int i=tlc.X; i<=brc.X; i++){
      for(int j=tlc.Y; j<=brc.Y; j++){
        int sourceId = tg.GetCellSourceId(new Vector2I(i,j));
        if(sourceId != -1) return true;
      }
    }
    return false;
  }

  public override void _EnterTree(){
    base._EnterTree();
  }
  public override void _Ready(){
    base._Ready();
    foreach(Node child in GetChildren()){
      child.QueueFree();
      RemoveChild(child);
    }
    Position = Vector2.Zero;
    collider = tilebounds;
  }
  public override void Awake(){
    base.Awake();
  }



}
