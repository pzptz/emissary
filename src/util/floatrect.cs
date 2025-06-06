


using System;
using System.Collections.Generic;
using Godot;
namespace Wax.Col;
public struct FloatRect: ICheck{
  public float x;
  public float y;
  public float w;
  public float h;
  public Vector2 tlc{
    get=>new Vector2(x,y);
  }
  public Vector2 brc{
    get=>new Vector2(x+w,y+h);
  }
  public Vector2 center {
    get=>new Vector2(x+w/2,y+h/2);
  }
  public Vector2 radius{
    get=>new Vector2(w/2,h/2);
  }
  public FloatRect(float x,float y, float w, float h){
    this.x=x; this.y=y; this.w=w; this.h=h;
  }
  public FloatRect(Vector2 tlc, Vector2 size):this(tlc.X,tlc.Y,size.X,size.Y){}
  public static FloatRect fromCorners(Vector2 tlc, Vector2 brc){
    return new FloatRect(tlc.X,tlc.Y,brc.X-tlc.X,brc.Y-tlc.Y);
  }
  public void expandXto(float loc){
    if(loc<x){
      w+=x-loc;
      x=loc;
    }
    if(loc>x+w){
      w+=loc-(x+w);
    }
  }
  public void expandYto(float loc){
    if(loc<y){
      h+=y-loc;
      y=loc;
    }
    if(loc>y+h){
      h+=loc-(y+h);
    }
  }
  public void invertY(){
    y=y+h;
    h=-h;
  }
  public bool CollidePoint(Vector2 p){
    return p.X>=x && p.Y>=y && p.X<x+w && p.Y<y+h;
  }
  public bool CollideRay(Vector2 p, Vector2 dir){
    Vector2 t1 = (tlc-p)/dir;
    Vector2 t2 = (brc-p)/dir;
    Vector2 maxs = t1.Max(t2);
    Vector2 mins = t1.Min(t2);
    float min = Math.Max(mins.X,mins.Y);
    float max = Math.Min(maxs.X,maxs.Y);
    return min<max && min<1 && max>0;
  }
  public bool CollideLine(Vector2 a, Vector2 b){
    Vector2 dir = b-a;
    return CollideRay(a,dir);
  }
  public bool CollideCircle(Vector2 p, float r){
    p=p-center;
    Vector2 d=Vector2.Zero.Max(new Vector2(Math.Abs(p.X)-w,Math.Abs(p.Y)-h));
    return d.X*d.X+d.Y*d.Y<r*r;
  }
  public bool CollideExRect(float ox, float oy, float ow, float oh){
    return x+w>ox && y+h>oy && x<ox+ow && y<oy+oh;
  }
  public bool CollideFr(FloatRect other){
    return CollideExRect(other.x, other.y, other.w, other.h);
  }
  public bool CollideRectSweep(FloatRect o, Vector2 sweep){
    FloatRect expanded = new FloatRect(x-o.w,y-o.h,w+o.w,h+o.h);
    return expanded.CollideRay(o.tlc,sweep);
  }
  public override string ToString(){
      return "FloatRect:{"+string.Format("x:{0}, y:{1}, w:{2}, h:{3}",x,y,w,h)+"} ";
  }
  public void expandAll(float a){
    x-=a; y-=a; w+=a*2; h+=a*2;
  }
  public FloatRect _intersect(FloatRect o){
    var c1 = tlc.Max(o.tlc);
    var c2 = brc.Max(o.brc);
    return fromCorners(c1,c2);
  }
  public static FloatRect bound(List<ICheck> c){
    var tlc = c[0].bounds.tlc;
    var brc = c[0].bounds.brc;
    for(int i=1; i<c.Count; i++){
      tlc = tlc.Min(c[i].bounds.tlc);
      brc = brc.Max(c[i].bounds.brc);
    }
    return fromCorners(tlc,brc);
  }
  public FloatRect _translate(Vector2 amount){
    return new FloatRect(x+amount.X,y+amount.Y,w,h);
  }
  public bool Check(Circle c)=>CollideCircle(c.pos,c.r);
  public bool Check(FloatRect o)=>CollideFr(o);
  public FloatRect bounds=>new FloatRect(x,y,w,h);
}

public struct Circle:ICheck{
  public Vector2 pos;
  public float r;
  public Circle(Vector2 pos, float r){
    this.pos=pos; this.r=r;
  }
  public bool Check(Circle c){
    var d2 = (c.pos-pos).LengthSquared();
    var lim = c.r+r;
    return d2<lim*lim;
  }
  public bool Check(FloatRect c)=>c.Check(this);
  public FloatRect bounds=>new FloatRect(pos.X-r,pos.Y-r,pos.X+r*2,pos.Y+r*2);
}

public interface ICheck{
  public bool Check(Circle c);
  public bool Check(FloatRect o);
  FloatRect bounds {get;}
}