using Godot;
using System;
using Godot.Collections;
using System.Collections.Generic;
using System.Threading.Tasks.Dataflow;

[Tracked]
public partial class Player : Actor{
	Sprite2D sprite;
  AnimationPlayer animation;
  private Node _dialogic;

  public override void _Ready() {
	base._Ready();
	sprite = GetNode<Sprite2D>("Sprite2D");
	animation = GetNode<AnimationPlayer>("AnimationPlayer");
	_dialogic = GetNode("/root/Dialogic");
  }

  static FloatRect normalHitbox = new FloatRect(-4,-11,8,11);
  static FloatRect normalHurtbox = new FloatRect(-4,-11,8,9);

  // Jump parameters
  float TERMINAL_VEL = 160f;
  float JUMP_SPEED_Y = -105f;
  float JUMP_SPEED_X = 40f;
  float WALLJUMP_SPEED_X = 120f;
  float WALLJUMP_FORCE_X = 0.15f;
  float COYOTE_TIME = 0.1f;
  float JUMP_DURATION = 0.2f;

  // Run parameters
  float RETAIN_SPEED_TIME = 0.06f;	// Don't slow down after impact for this duration
  
  // Audio reference
  private AudioManager _audioManager;

  float jumpControlTimer = 0;
  float jumpControlSpeed = 0;
  bool grounded;
  float coyoteTimer = 0f;
  bool coyoteJumpAvailable = false;
  float retainSpeedTimer = 0;	
  float forceX = 0;
  int facing=1;
  int inputX=>forceX==0?Inputs.hfacing:Math.Sign(forceX);
  bool canFlatjump => coyoteJumpAvailable || grounded || gjump;
  
  Vector2 spawnpoint;
  
  private Node _dialogic;
  enum State {
    normal,
    rolling,
  }
  State state;
  GrappleHook grapple = null;
  public override void _Ready() {
    base._Ready();
    _dialogic = GetNode("/root/Dialogic");
    _audioManager = GetNode<AudioManager>("/root/AudioManager");
  }

  public override void _EnterTree(){
    base._EnterTree();
    collider = normalHitbox;
  }

  public override void Awake(){
    spawnpoint = getSpawnpointFromName(LevelTransition.nextSpawnpointName);
    spawn();
  }

  Vector2 getSpawnpointFromName(string name){
    //GD.Print("Looking for spawnpoint " + name);
    if (name == "") return wpos;

    foreach(Spawnpoint s in Level.Tracker.GetEntities<Spawnpoint>()) {
      // GD.Print("Checking Spawnpoint " + s.Name);
      if (s.Name == LevelTransition.nextSpawnpointName) {
        //GD.Print("Spawnpoint " + s.Name + " found "+s.wpos.ToString());
        return s.wpos;
      }
    }
    return wpos;
  }
  public bool alive = true;

  void playSound(string filename) {
    if (_audioManager != null) {
      GD.Print($"Playing {filename} sound");
      _audioManager.PlaySfx($"{filename}.wav");
    } else {
      GD.PrintErr("Cannot play sound: AudioManager is null");
    }
  }

  public void spawn(){
		wpos = getSpawnpointFromName(LevelTransition.nextSpawnpointName);;
    speed = Vector2.Zero;
    jumpControlSpeed = 0;
    jumpControlTimer = 0f;
    grounded = false;
    coyoteTimer = 0f;
    retainSpeedTimer = 0f;
    forceX = 0;
    coyoteJumpAvailable = false;
    alive = true;
  	GD.Print("Spawn at " + wpos);
    playSound("spawn");
  }
  
  void normaljump(){
    GD.Print("jump");
    state = State.normal;
    coyoteJumpAvailable = false;
    jumpControlTimer = JUMP_DURATION;
    if(!grappleJump()){
      speed.Y = JUMP_SPEED_Y;
      speed.X = rolling?rollbasespeed*(Inputs.hfacing==0?facing:Inputs.hfacing):speed.X+inputX*JUMP_SPEED_X;
    }
    speed += liftspeed;
    jumpControlSpeed = speed.Y;
    playSound("jump");
  }
  
  void wallJump(int side){
    GD.Print("wj");
    Inputs.jump.ConsumeBuffer();
    jumpControlTimer = JUMP_DURATION;
    Solid s = Level.col.CheckCollideFirst<Solid>(this,wpos+new Vector2(-side, 0));
    giveLiftspeed(s.liftspeed);
    speed.Y = JUMP_SPEED_Y;
    speed.X = side*WALLJUMP_SPEED_X;
    speed+=liftspeed;
    jumpControlSpeed = speed.Y;
    if(Inputs.hfacing!=0) forceX = side*WALLJUMP_FORCE_X;
    playSound("walljump");
  }

  public void normalUpdate(float dt){
    if(canFlatjump){
      if(Inputs.jump.ConsumeBuffer())normaljump();
    } else {
      if(Inputs.jump.hasBuffer){
        if(Level.col.CheckCollideFirst<Solid>(this,wpos+new Vector2(1,0))!=null)wallJump(-1);
        if(Level.col.CheckCollideFirst<Solid>(this,wpos+new Vector2(-1,0))!=null)wallJump(1);
      }
    }
    if(tryStartRoll()) return;
    TERMINAL_VEL = Util.approach(TERMINAL_VEL,Inputs.vfacing == 1?240f:160f,300*dt);

    if(!grounded) speed.Y = Util.approach(speed.Y,TERMINAL_VEL,900*dt*(Inputs.vfacing==-1?0.5f:1));
    if(jumpControlTimer>0)speed.Y = Mathf.Min(speed.Y,jumpControlSpeed);

    float normalSpeed = grounded?90f:110f;
    float fac = Math.Sign(speed.X)==inputX && Math.Abs(speed.X)>normalSpeed?500f:1000f;
    if(!grounded) fac=2*fac/3;
    speed.X = Util.approach(speed.X,inputX*normalSpeed,fac*dt);

    if(gjump){
      speed-=grapple.getImpul()*dt;
      speed = grapple.getAbsl();
      if(grounded && !Inputs.grapple.held) grappleFails();
    }

    tryShootGrapple();
    //if(speed.X!=0)GD.Print($"{speed.X} {speed.Y}");
  }

  Vector2 rolldir;
  Vector2 rollspeed;
  bool hasRoll = false;
  bool rolling = false;
  const float rollbasespeed = 240f;
  const float rolldivespeed = 100;
  const float rollboostspeed = -240;
  const int rollframes = 5;
  const int rollrecoveryframes = 5;
  const int rollrecoveryspeed = 160;
  IEnumerator<float?> rollRoutine(){
    rolling = true;
    for(int i=0; i<4; i++) yield return null;
    if(Inputs.hfacing!=0) rolldir = new Vector2(Inputs.hfacing,0);
    else if(Inputs.vfacing!=0) rolldir = new Vector2(0,Inputs.vfacing);
    else rolldir = new Vector2(facing, 0);
    if(rolldir.X !=0){
      rollspeed = new Vector2(rolldir.X*Mathf.Max(rollbasespeed,rolldir.X*speed.X),0);
      if(rollspeed.X*liftspeed.X>0) rollspeed.X+=liftspeed.X;
    } else {
      rollspeed = new Vector2(rolldir.Y == 1?speed.X:0,rolldir.Y==1?Mathf.Max(speed.Y,rolldivespeed):rollboostspeed);
    }
    if(rolldir.Y == -1) goto rollRecover;
    GD.Print(rollspeed);

    //rollPhase:
    for(int i=0; i<rollframes; i++){
      speed = rollspeed;
      if(canFlatjump && Inputs.jump.ConsumeBuffer()){
        normaljump(); goto end;
      }
      if(grounded && i>5) hasRoll = true;
      yield return null;
    }
    
    rollRecover:
    state = State.normal;
    for(int i=0; i<rollrecoveryframes; i++){
      if(state != State.normal) yield break;
      if(canFlatjump && Inputs.jump.ConsumeBuffer()){
        normaljump(); goto end;
      }
      if(rolldir.X != 0) speed.X = rolldir.X*rollrecoveryspeed;
      yield return null;
    }
    end:
    rolling = false;
    yield break;
  }
  bool tryStartRoll(){
    if(hasRoll && Inputs.roll.ConsumeBuffer()){
      state = State.rolling;
      speed = Vector2.Zero;
      hasRoll = false;
      Add(new Coroutine(rollRoutine()));
      return true;
    }
    return false;
  }
  public void Die(){
    alive = false;
  }

  public override void Update(float dt){
    // Interact with LevelTransition objects 
    if(!alive) spawn();
    foreach(IPlayerCollider pc in Level.col.CheckCollideAll<IPlayerCollider>(this)){
      pc.onPlayer(this);
      if(!alive) break;
    }

	grounded = Level.col.CheckCollideFirst<Solid>(this,wpos+Vector2.Down)!=null && speed.Y>=0;

    // Update coyote timer
    if(grounded){
      coyoteJumpAvailable = true;
      coyoteTimer = COYOTE_TIME;
      if(state != State.rolling)hasRoll = true;
      jumpControlTimer = 0;
      hasGrapple = true;
    } else {
      coyoteTimer = Util.approach(coyoteTimer, 0, dt);
      if (coyoteTimer == 0) {
        coyoteJumpAvailable = false;
      }
    }
    if(jumpControlTimer>0){
      jumpControlTimer-=dt;
      if(!Inputs.jump.held){
        jumpControlTimer =0;
      } 
    }
    if(forceX!=0) forceX = Util.approach(forceX, 0, dt);
    if(inputX!=0) facing = inputX;

    base.Update(dt);
    //if(jumpControlTimer>0) GD.Print(jumpControlTimer);
    switch(state){
      case State.normal: normalUpdate(dt); break;
      
    }


	// Stop player on impact with impact
	bool vsuc = MoveV(speed.Y*dt, onCollideV);
	bool hsuc = MoveH(speed.X*dt);
	if(vsuc||hsuc){
	  if(retainSpeedTimer>0)retainSpeedTimer-=dt;
	  else{
		if(vsuc){
		  speed.Y=0;
		  movementFrac.Y=0;
		}
		if(hsuc){
          speed.X=0;
          movementFrac.X=0;
        }
	  }
	} else {
	  retainSpeedTimer = 0.06f;
	}
    QueueRedraw();
  }
  void onCollideV(CollisionInfo d){
    if(d.target<0) jumpControlTimer = 0;
    speed.Y=0;
  }

  public override void giveLiftspeed(Vector2 v){
    if(v.Y < 0 )v.Y = 0;
    base.giveLiftspeed(v);
  }
  public override void _Draw(){
    base._Draw();
    if(grapple != null){
      DrawLine(grappleOrigin, ToLocal(grapple.wpos*Main.GLOBSCALE), Colors.Red, 2.0f);

    }
  }
  bool hasGrapple = true;
  const float grappleSpeed = 300;
  const float grappleBoost = 80;
  public static Vector2 grappleOrigin = new(0,-5);
  public void tryShootGrapple(){
    if(grapple == null && hasGrapple && Inputs.grapple.ConsumeBuffer()){
      Vector2 gs;
      hasRoll = true;
      hasGrapple = false;
      if(Inputs.hfacing == 0 && Inputs.vfacing !=0){
        gs = new Vector2(0,Inputs.vfacing);
      } else {
        gs = new Vector2(Inputs.hfacing == 0?facing:Inputs.hfacing,0);
        speed -= gs*grappleBoost;
      }
      GD.Print($"{gs} {speed+gs*grappleSpeed}");
      Level.Add(grapple = new GrappleHook(this, speed+gs*grappleSpeed));
    }
  }
  bool gjump = false;
  public void removeGrapple(){
    Level.Remove(grapple);
    grapple = null;
    gjump = false;
  }
  public void grappleFails(){
    removeGrapple();
  }
  public void grappleLands(){
    gjump = true;
  }
  const float gjumpSpeed = 100;
  public bool grappleJump(){
    if(gjump && !grounded && !coyoteJumpAvailable){
      gjump  =false;
      Vector2 nspeed = speed + (grapple.wpos - wpos).Normalized()*gjumpSpeed;
      if(Inputs.vfacing != -1){
        nspeed.Y = Mathf.Min(nspeed.Y,speed.Y);
        coyoteJumpAvailable = false;
      } 
      speed = nspeed;
      removeGrapple();
      return true;
    }
    return false;
		if (!grounded)
{
	animation.Play("jump");
}
else{
	if (inputX != 0)
	{
		if (animation.CurrentAnimation != "running")
	animation.Play("running");
	  sprite.FlipH = inputX < 0;

	  animation.Play("running");
	}
	else
	{

	  animation.Play("standing");
	}
}
	
  }

  public override void _Input(InputEvent @event)
  {
    if (@event.IsActionPressed("interact"))
    {
      // Find closest interactable
      Area2D interactionRange = GetNode<Area2D>("InteractionRadius");
      Array<Area2D> interactables = interactionRange.GetOverlappingAreas();
      // Unlike gdscript, Godot's C# library doesn't support lambdas, so we do this the old fashioned way
      Area2D closest = null;
      float closestDistance = float.MaxValue;
      foreach (Area2D interactable in interactables)
      {
        float distance = Position.DistanceTo(interactable.Position);
        if (distance < closestDistance)
        {
          closestDistance = distance;
          closest = interactable;
        }
      }
      if (closest == null)
      {
        return;
      }
      GD.Print($"Closest interactable: {closest}");
      Conversationalist conversationalist = closest.GetParent<Conversationalist>();
      // Handle dialog stuff
      // if (_dialogic.Get("current_timeline") != null) {
      // 	return;
      // }
      _dialogic.Call("start", conversationalist.timeline);
      GetViewport().SetInputAsHandled();

      GD.Print("interact");
    }
  }

}
