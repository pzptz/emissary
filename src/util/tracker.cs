

using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

[AttributeUsage(AttributeTargets.Class|AttributeTargets.Interface, Inherited = true)]
public class TrackedAttribute:Attribute{}

public class Tracker{
  Dictionary<Type, HashSet<Entity>> entTracker = new();
  Dictionary<Type, HashSet<Type>> trackedAs = new();
  public void Add(Entity e){
    Type t = e.GetType();
    if(!trackedAs.TryGetValue(t, out var h)){
      trackedAs.Add(t,h = new());
      for(Type c=t; c!=null && c!=typeof(object); c=c.BaseType){
        if(Attribute.IsDefined(c, typeof(TrackedAttribute))){
          h.Add(c);
          if(!entTracker.ContainsKey(c))entTracker.Add(c,new());
        }
      }
      foreach(var i in t.GetInterfaces()){
        if(Attribute.IsDefined(i,typeof(TrackedAttribute))){
          h.Add(i);
          if(!entTracker.ContainsKey(i))entTracker.Add(i,new());
        }
      }
    }
    foreach(Type ty in h) entTracker[ty].Add(e);
  }
  public void Remove(Entity e){
    if(e == null){
      GD.Print("null entity removed?");
      return;
    }
    if(trackedAs.TryGetValue(e.GetType(),out var h))foreach(var t in h){
      entTracker[t].Remove(e);
    }
  }
  public Entity GetEntity<T>(){
    if(entTracker.TryGetValue(typeof(T), out var h)){
      if(h.Count==0) return null;
      return h.First();
    }
    return null;
  }
  public IEnumerable<T> GetEntities<T>(){
    if(entTracker.TryGetValue(typeof(T), out var h)){
      return new List<T>(h.Cast<T>());
    }
    return Enumerable.Empty<T>();
  } 


  Dictionary<Type, HashSet<Component>> compTracker = new();
  public void Add(Component e){
    Type t = e.GetType();
    if(!trackedAs.TryGetValue(t, out var h)){
      trackedAs.Add(t,h = new());
      for(Type c=t; c!=null && c!=typeof(object); c=c.BaseType){
        if(Attribute.IsDefined(c, typeof(TrackedAttribute))){
          h.Add(c);
          if(!compTracker.ContainsKey(c))compTracker.Add(c,new());
        }
      }
      foreach(var i in t.GetInterfaces()){
        if(Attribute.IsDefined(i,typeof(TrackedAttribute))){
          h.Add(i);
          if(!compTracker.ContainsKey(i))compTracker.Add(i,new());
        }
      }
    }
    foreach(Type ty in h) compTracker[ty].Add(e);
  }
  public void Remove(Component e){
    if(e == null){
      GD.Print("null component removed?");
      return;
    }
    if(trackedAs.TryGetValue(e.GetType(),out var h))foreach(var t in h){
      compTracker[t].Remove(e);
    }
  }
  public Component GetComponent<T>(){
    if(compTracker.TryGetValue(typeof(T), out var h)){
      if(h.Count==0) return null;
      return h.First();
    }
    return null;
  }
  public IEnumerable<T> GetComponents<T>(){
    if(compTracker.TryGetValue(typeof(T), out var h)){
      return new List<T>(h.Cast<T>());
    }
    return Enumerable.Empty<T>();
  } 
}