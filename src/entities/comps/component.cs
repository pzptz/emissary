


public abstract class Component{
  public Entity entity = null;
  public virtual void Update(float dt){

  }
  public virtual void EntityRemoved(Entity e){

  }
  public virtual void RemoveSelf(){
    if(entity!=null) entity.Remove(this);
  }
  public virtual void Added(){
  }
}