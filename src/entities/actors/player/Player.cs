using Godot;
using System;
using Godot.Collections;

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
  
  // Audio reference
  private AudioManager _audioManager;

  float jumpControlTimer = 0;
  float jumpControlSpeed = 0;
  bool grounded;
  float coyoteTimer = 0f;
  bool coyoteJumpAvailable = false;
  float retainSpeedTimer = 0;	
  float forceX = 0;
  int inputX=>forceX==0?Inputs.hfacing:Math.Sign(forceX);
  
  Vector2 spawnpoint;
  
  private Node _dialogic;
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

  void playSound(string filename) {
    if (_audioManager != null) {
      GD.Print($"Playing {filename} sound");
      _audioManager.PlaySfx($"{filename}.wav");
    } else {
      GD.PrintErr("Cannot play sound: AudioManager is null");
    }
  }

  void spawn(){
    Position = spawnpoint;
    speed = Vector2.Zero;
    jumpControlSpeed = 0;
    jumpControlTimer = 0f;
    grounded = false;
    coyoteTimer = 0f;
    retainSpeedTimer = 0f;
    forceX = 0;
    coyoteJumpAvailable = false;
  	GD.Print("Spawn at " + Position);
    playSound("spawn");
  }
  
  void normaljump(){
    //GD.Print("jump");
    coyoteJumpAvailable = false;
    jumpControlTimer = JUMP_DURATION;
    speed.Y = JUMP_SPEED_Y;
    speed.X += inputX*JUMP_SPEED_X;
    jumpControlSpeed = speed.Y;
    playSound("jump");
  }
  
  void wallJump(int side){
    Inputs.jump.ConsumeBuffer();
    jumpControlTimer = JUMP_DURATION;
    speed.Y = JUMP_SPEED_Y;
    speed.X = side*WALLJUMP_SPEED_X;
    jumpControlSpeed = speed.Y;
    if(Inputs.hfacing!=0) forceX = side*WALLJUMP_FORCE_X;
    playSound("walljump");
  }
  

  public override void Update(float dt){
    base.Update(dt);

    // Interact with LevelTransition objects 
    Level.col.Collide<LevelTransition>(this);

    // Interact with hazards
    if(Level.col.CheckCollideFirst<Hazard>(this) != null) {
      spawn();
      return;
    } 

    grounded = Level.col.CheckCollideFirst<Solid>(this,wpos+Vector2.Down)!=null && speed.Y>=0;

    // Update coyote timer
    if(grounded){
      coyoteJumpAvailable = true;
      coyoteTimer = COYOTE_TIME;
    } else {
      coyoteTimer = Util.approach(coyoteTimer, 0, dt);
      if (coyoteTimer == 0) {
        coyoteJumpAvailable = false;
      }
    }

    if(grounded || coyoteJumpAvailable){
      jumpControlTimer = 0;
      if(Inputs.jump.ConsumeBuffer())normaljump();
    } else {
      if(Inputs.jump.hasBuffer){
        if(Level.col.CheckCollideFirst<Solid>(this,wpos+new Vector2(1,0))!=null)wallJump(-1);
        if(Level.col.CheckCollideFirst<Solid>(this,wpos+new Vector2(-1,0))!=null)wallJump(1);
      }
    }
    TERMINAL_VEL = Util.approach(TERMINAL_VEL,Inputs.vfacing == 1?240f:160f,300*dt);

    if(!grounded) speed.Y = Util.approach(speed.Y,TERMINAL_VEL,900*dt*(Inputs.vfacing==-1?0.5f:1));
    if(jumpControlTimer>0){
      jumpControlTimer-=dt;
      if(Inputs.jump.held){
        speed.Y = Mathf.Min(speed.Y,jumpControlSpeed);
      } else {
        jumpControlTimer=0;
      }
    }
    if(forceX!=0) forceX = Util.approach(forceX, 0, dt);
	
    float normalSpeed = grounded?90f:110f;
    float fac = Math.Sign(speed.X)==inputX && Math.Abs(speed.X)<normalSpeed?500f:1000f;
    if(!grounded) fac=2*fac/3;
    speed.X = Util.approach(speed.X,inputX*normalSpeed,fac*dt);
    //if(speed.X!=0)GD.Print($"{speed.X} {speed.Y}");

    // Stop player on impact with impact
    bool vsuc = MoveV(speed.Y*dt);
    bool hsuc = MoveH(speed.X*dt);
    if(vsuc||hsuc){
      if(retainSpeedTimer>0)retainSpeedTimer-=dt;
      else{
        if(vsuc){
          speed.Y=0;
          jumpControlTimer=0;
        } 
        if(hsuc) speed.X=0;
      }
    } else {
      retainSpeedTimer = 0.06f;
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
