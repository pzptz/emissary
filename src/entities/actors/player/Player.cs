using Godot;
using System;
using Godot.Collections;
using System.Collections.Generic;

[Tracked]
public partial class Player : Actor{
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
  
  

  float jumpControlTimer = 0;
  float jumpControlSpeed = 0;
  bool grounded;
  float coyoteTimer = 0f;
  bool coyoteJumpAvailable = true;
  float retainSpeedTimer = 0;	
  float forceX = 0;
  int facing=1;
  int inputX=>forceX==0?Inputs.hfacing:Math.Sign(forceX);
  
  Vector2 spawnpoint;
  
  private Node _dialogic;
  enum State {
    normal,
    rolling,
  }
  State state;
  public override void _Ready() {
    base._Ready();
    _dialogic = GetNode("/root/Dialogic");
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
    // GD.Print("Looking for spawnpoint " + name);
    if (name == "") return Position;

    foreach(Spawnpoint s in Level.Tracker.GetEntities<Spawnpoint>()) {
      // GD.Print("Checking Spawnpoint " + s.Name);
      if (s.Name == LevelTransition.nextSpawnpointName) {
        // GD.Print("Spawnpoint " + s.Name + " found");
        return s.Position;
      }
    }
    return Position;
  }

  void spawn(){
		Position = spawnpoint;
  	GD.Print("Spawn at " + Position);
  }
  void normaljump(){
    //GD.Print("jump");
    state = State.normal;
    coyoteJumpAvailable = false;
    jumpControlTimer = JUMP_DURATION;
    speed.Y = JUMP_SPEED_Y;
    speed.X += inputX*JUMP_SPEED_X;
    speed += liftspeed;
    jumpControlSpeed = speed.Y;
  }
  void wallJump(int side){
    Inputs.jump.ConsumeBuffer();
    jumpControlTimer = JUMP_DURATION;
    Solid s = Level.col.CheckCollideFirst<Solid>(this,wpos+new Vector2(side, 0));
    giveLiftspeed(s.liftspeed);
    speed.Y = JUMP_SPEED_Y;
    speed.X = side*WALLJUMP_SPEED_X;
    speed+=liftspeed;
    jumpControlSpeed = speed.Y;
    if(Inputs.hfacing!=0) forceX = side*WALLJUMP_FORCE_X;
  }

  public void normalUpdate(float dt){
    if(grounded || coyoteJumpAvailable){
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
    //if(speed.X!=0)GD.Print($"{speed.X} {speed.Y}");
  }

  Vector2 rolldir;
  Vector2 rollspeed;
  bool hasRoll = false;
  const float rollbasespeed = 240f;
  const float rolldivespeed = 100;
  const float rollboostspeed = -240;
  const int rollframes = 10;
  const int rollrecoveryframes = 5;
  const int rollrecoveryspeed = 160;
  IEnumerator<float?> rollRoutine(){
    for(int i=0; i<4; i++) yield return null;
    if(Inputs.hfacing!=0) rolldir = new Vector2(Inputs.hfacing,0);
    else if(Inputs.vfacing!=0) rolldir = new Vector2(0,Inputs.vfacing);
    else rolldir = new Vector2(facing, 0);
    if(rolldir.X !=0){
      rollspeed = new Vector2(rolldir.X*Mathf.Max(rollbasespeed,rolldir.X*speed.X),0);
    } else {
      rollspeed = new Vector2(rolldir.Y == 1?speed.X:0,rolldir.Y==1?Mathf.Max(speed.Y,rolldivespeed):rollboostspeed);
    }
    if(rolldir.Y == -1) goto rollRecover;

    //rollPhase:
    for(int i=0; i<rollframes; i++){
      speed = rollspeed;
      if(grounded && Inputs.jump.ConsumeBuffer()){
        normaljump(); yield break;
      }
      yield return null;
    }
    
    rollRecover:
    state = State.normal;
    for(int i=0; i<rollrecoveryframes; i++){
      if(state != State.normal) yield break;
      if(grounded && Inputs.jump.ConsumeBuffer()){
        normaljump(); yield break;
      }
      if(rolldir.X != 0) speed.X = rolldir.X*rollrecoveryspeed;
      yield return null;
    }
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

  public override void Update(float dt){
    // Interact with LevelTransition objects 
    Level.col.CollideCB<LevelTransition>(this);

    grounded = Level.col.CheckCollideFirst<Solid>(this,wpos+Vector2.Down)!=null && speed.Y>=0;

    // Update coyote timer
    if(grounded){
      coyoteJumpAvailable = true;
      coyoteTimer = COYOTE_TIME;
      if(state != State.rolling)hasRoll = true;
      jumpControlTimer = 0;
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
    if(jumpControlTimer>0) GD.Print($"ack1 {movementFrac.Y} {speed.Y}");
    bool vsuc = MoveV(speed.Y*dt, onCollideV);
    if(jumpControlTimer>0) GD.Print($"ack2 {movementFrac.Y} {speed.Y}");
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
  }
  void onCollideV(CollisionInfo d){
    if(jumpControlTimer>0) GD.Print($"ack {movementFrac.Y} {speed.Y}");
    if(d.target<0) jumpControlTimer = 0;
    speed.Y=0;
  }

  public override void giveLiftspeed(Vector2 v){
    if(v.Y < 0 )v.Y = 0;
    base.giveLiftspeed(v);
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
