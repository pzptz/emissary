
using Wax.Col;

[Tracked]
public interface IPlayerCollider:ICollidable{
  public void onPlayer(Player p){}
}
[Tracked]
public interface IActorCollider:ICollidable{
  public void onActor(Actor a){}
}
