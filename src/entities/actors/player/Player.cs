using Godot;
using System;
using System.Collections.Generic;
using Wax.Col;

[Tracked]
public partial class Player : Actor{
	Sprite2D sprite;
  AnimationPlayer animation;
  Camera2D camera;
  private Node _dialogic;

 public override void _Ready() {
    base._Ready();
    sprite = GetNode<Sprite2D>("Sprite2D");
    animation = GetNode<AnimationPlayer>("AnimationPlayer");
    camera = GetNode<Camera2D>("Camera2D");
    _dialogic = GetNode("/root/Dialogic");
    _dialogic.Connect("timeline_ended", Callable.From(_onTimelineEnded));
    _dialogic.ProcessMode = ProcessModeEnum.Always;
    SignalBus.SafeConnect(
      SignalBus.SignalName.PlayerDeath,
      Callable.From(Die)
    );
    
    AddToGroup("Player");
    
    // Just print debug info, don't do any spawning
    GD.Print($"LevelTransition.loadFromSave: {LevelTransition.loadFromSave}");
    GD.Print($"LevelTransition.savedPlayerPosition: {LevelTransition.savedPlayerPosition}");
}
  // Method to set the player position after spawn
  private void SetSavedPosition(Vector2 position)
  {
    // Set the player position to the saved position
    GlobalPosition = position;
    GD.Print($"Player position set to saved position (deferred): {GlobalPosition}");
    camera.ResetSmoothing();
  }

  // Method to show the load notification after a delay
  private void ShowLoadNotification()
  {
    // Create our own notification directly without using NotificationManager
    try
    {
      if (IsInstanceValid(this))
      {
        GD.Print("Showing load notification directly");
        
        // Create a CanvasLayer to ensure the notification displays on top
        var canvasLayer = new CanvasLayer();
        canvasLayer.Layer = 100; // High layer to be on top
        AddChild(canvasLayer);
        
        // Create a new notification label
        var label = new Label();
        label.Text = "Game loaded successfully!";
        label.HorizontalAlignment = HorizontalAlignment.Center;
        label.VerticalAlignment = VerticalAlignment.Center;
        label.Size = new Vector2(400, 50);
        label.Position = new Vector2(GetViewport().GetVisibleRect().Size.X / 2 - 200, 50);
        label.Modulate = new Color(1, 1, 1, 0);
        
        canvasLayer.AddChild(label);
        
        // Fade in
        var tween = CreateTween();
        tween.TweenProperty(label, "modulate", new Color(1, 1, 1, 1), 0.5f);
        
        // Wait
        tween.TweenInterval(2.0f);
        
        // Fade out and remove
        tween.TweenProperty(label, "modulate", new Color(1, 1, 1, 0), 0.5f);
        tween.TweenCallback(Callable.From(() => {
          if (IsInstanceValid(canvasLayer))
          {
            canvasLayer.QueueFree();
          }
        }));
      }
    }
    catch (Exception ex)
    {
      GD.PrintErr($"Error in ShowLoadNotification: {ex.Message}");
    }
  }

  static FloatRect normalHitbox = new FloatRect(-4,-20,8,20);
  static FloatRect normalHurtbox = new FloatRect(-4,-25,8,20);

  // Jump parameters
  float TERMINAL_VEL = 260f;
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
  bool coyoteJumpAvailable = false;
  float retainSpeedTimer = 0;	
  float forceX = 0;
  int facing=1;
  int inputX=>forceX==0?Inputs.hfacing:Math.Sign(forceX);
  bool canFlatjump => coyoteJumpAvailable || grounded || gjump;
  
  public Vector2 spawnpoint;
  
  enum State {
    normal,
    rolling,
  }
  State state;
  GrappleHook grapple = null;

  public override void _EnterTree(){
    base._EnterTree();
    collider = normalHitbox;
  }

  public override void Awake(){
    collider = normalHitbox;
    spawnpoint = getSpawnpointFromName(LevelTransition.nextSpawnpointName);
    spawn();
  }
  
  public void SetRespawnPoint(Vector2 newPos) {
    spawnpoint = newPos;
  }

  Vector2 getSpawnpointFromName(string name){
    //GD.Print("Looking for spawnpoint " + name);
    if (name == "") return Level.Tracker.GetEntity<Spawnpoint>().wpos;

    foreach(Spawnpoint s in Level.Tracker.GetEntities<Spawnpoint>()) {
      if (s.Name == LevelTransition.nextSpawnpointName) {
        return s.wpos;
      }
    }
    return wpos;
  }

  public bool alive = true;

  void playSound(string filename) {
    AudioManager.PlaySfx($"{filename}.wav");
  }
public void spawn(){
    // Check if we're loading from a save file first
    if (LevelTransition.loadFromSave) {
        // Set position to the saved position instead of spawnpoint
        wpos = LevelTransition.savedPlayerPosition;
        
        // IMPORTANT: Update the spawnpoint so future respawns use the loaded position
        spawnpoint = LevelTransition.savedPlayerPosition;
        
        GD.Print($"spawn() called - setting position to saved position: {wpos}");
        GD.Print($"Updated spawnpoint to: {spawnpoint}");
        
        // Reset the flag now that we've used it
        LevelTransition.loadFromSave = false;
    } else {
        // Normal spawn behavior when not loading from save
        wpos = spawnpoint;
        GD.Print("Spawn at " + wpos);
    }
    
    // Common spawn logic for both cases
    speed = Vector2.Zero;
    jumpControlSpeed = 0;
    jumpControlTimer = 0f;
    grounded = false;
    coyoteTimer = 0f;
    retainSpeedTimer = 0f;
    forceX = 0;
    coyoteJumpAvailable = false;
    alive = true;
    camera.ResetSmoothing();  // Center camera to player
    camera.Position = Vector2.Zero;
    camera.Zoom = Vector2.One;
    CameraTrigger.last = null;
  	GD.Print("Spawn at " + wpos);
  }
  
  void normaljump(){
    state = State.normal;
    coyoteJumpAvailable = false;
    jumpControlTimer = JUMP_DURATION;
    if(!grappleJump()){
      speed.Y = JUMP_SPEED_Y;
      speed.X = rolling?rollbasespeed*(Inputs.hfacing==0?facing:Inputs.hfacing):speed.X+inputX*JUMP_SPEED_X;
      speed += liftspeed;
      jumpControlSpeed = speed.Y;
    } else {
      jumpControlSpeed = Mathf.Clamp(speed.Y,-240,0);
    }
    Random rnd = new Random();
    int njump = rnd.Next(1, 12);
    playSound($"jump{njump}");
  }
  
  void wallJump(int side){
    Inputs.jump.ConsumeBuffer();
    jumpControlTimer = JUMP_DURATION;
    Solid s = Level.col.CheckCollideFirst<Solid>(this,wpos+new Vector2(-side, 0));
    giveLiftspeed(s.liftspeed);
    speed.Y = JUMP_SPEED_Y;
    speed.X = side*WALLJUMP_SPEED_X;
    speed+=liftspeed;
    jumpControlSpeed = speed.Y;
    if(Inputs.hfacing!=0) forceX = side*WALLJUMP_FORCE_X;
    Random rnd = new Random();
    int njump = rnd.Next(1, 12);
    playSound($"jump{njump}");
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

    if(grounded || !gjump || grapple == null){
      TERMINAL_VEL = Util.approach(TERMINAL_VEL,Inputs.vfacing == 1?320:240f,300*dt);

      if(!grounded) speed.Y = Util.approach(speed.Y,TERMINAL_VEL,900*dt*(Inputs.vfacing==-1?0.5f:1));
      if(jumpControlTimer>0)speed.Y = Mathf.Min(speed.Y,jumpControlSpeed);

      float normalSpeed = grounded?90f:110f;
      float fac = Math.Sign(speed.X)==inputX && Math.Abs(speed.X)>normalSpeed?400f:1000f;
      if(!grounded) fac=2*fac/3;
      if(!grounded && Math.Sign(speed.X) == inputX) fac=fac/2;

      speed.X = Util.approach(speed.X,inputX*normalSpeed,fac*dt);

      if(gjump){
        speed-=grapple.getImpul()*dt;
        speed = grapple.getAbsl();
        if(grounded && !Inputs.grapple.held) grappleFails();
      }
    }else {
      speed+=grapple.getGravDir()*900*dt;
      speed+=grapple.getForcexDir(Inputs.hfacing)*(Math.Abs(speed.X)<160?80:20)*dt;
      if(speed.Length()>500){
        float fac = Mathf.Min(speed.Length()-500,500*dt);
        Vector2 friction = -speed.Normalized();
        speed+=fac*friction;
      }
      speed-=grapple.getImpul()*dt;
      if(gjump)speed = grapple.getAbsl();
    }

    tryShootGrapple();
    //if(speed.X!=0)GD.Print($"{speed.X} {speed.Y}");
  }

  Vector2 rolldir;
  Vector2 rollspeed;
  bool hasRoll = false;
  bool rolling = false;
  bool downflag = false;
  const float rollbasespeed = 240f;
  const float rolldivespeed = 100;
  const float rollboostspeed = -240;
  const int rollframes = 5;
  const int rollrecoveryframes = 5;
  const int rollrecoveryspeed = 160;
  IEnumerator<float?> rollRoutine(Vector2 ispeed){
    rolling = true;
    for(int i=0; i<4; i++) yield return null;
    if(Inputs.hfacing!=0) rolldir = new Vector2(Inputs.hfacing,0);
    else if(Inputs.vfacing!=0) rolldir = new Vector2(0,Inputs.vfacing);
    else rolldir = new Vector2(facing, 0);
    if(rolldir.X !=0){
      rollspeed = new Vector2(rolldir.X*Mathf.Max(rollbasespeed,rolldir.X*ispeed.X),0);
      if(rollspeed.X*liftspeed.X>0) rollspeed.X+=liftspeed.X;
    } else {
      rollspeed = new Vector2(rolldir.Y == 1?ispeed.X:0,rolldir.Y==1?Mathf.Max(ispeed.Y,rolldivespeed):rollboostspeed);
      downflag = true;
    }
    if(rolldir.Y == -1) goto rollRecover;
    //rollPhase:
    for(int i=0; i<rollframes; i++){
      //GD.Print($"init {speed}");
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
      //GD.Print($"recover {speed}");
      if(state != State.normal) yield break;
      if(canFlatjump && Inputs.jump.ConsumeBuffer()){
        normaljump(); goto end;
      }
      if(rolldir.X != 0) speed.X = rolldir.X*rollrecoveryspeed;
      yield return null;
    }
    end:
    //GD.Print($"end {speed}");
    rolling = false;
    yield break;
  }
  bool tryStartRoll(){
    if(hasRoll && Inputs.roll.ConsumeBuffer()){
      Random rnd = new Random();
      int njump = rnd.Next(1, 12);
      playSound($"jump{njump}");
      state = State.rolling;
      Vector2 ispeed = speed;
      speed = Vector2.Zero;
      hasRoll = false;
      Add(new Coroutine(rollRoutine(ispeed)));
      return true;
    }
    return false;
  }

  class Deathparticle{
    public static List<Deathparticle> isnt = new();
    public Vector2 pos;
    public Vector2 vel;
    public float time;
    public const float duration = 0.5f;
    public Deathparticle(float theta){
      vel = new Vector2(Mathf.Cos(theta), Mathf.Sin(theta))*150;
      pos = vel.Normalized()*10;
    }
    public static void advance(float time){
      float tfac = time;
      for(int i=0; i<isnt.Count; i++){
        Deathparticle p = isnt[i];
        p.time+=time;
        p.vel = p.vel.Rotated(MathF.PI*Mathf.Pi/1.5f/duration*Mathf.Sin(Mathf.Pi*p.time/duration)*time);
        p.pos+=p.vel*time;
      }
    }
    public static void draw(Player p){
      foreach(var d in isnt)
        p.DrawRect(new Rect2(d.pos.X-2, d.pos.Y-16, 4, 4), Colors.White, filled: true);
    }
  }
  IEnumerator<float?> DieSequence(){
    collidable = false;
    if(grapple!=null)removeGrapple();
    foreach(RespawnAction r in Level.Tracker.GetComponents<RespawnAction>()){
      r.act(false);
    }
    for(int i=0; i<10; i++){
      Deathparticle.isnt.Add(new Deathparticle(i*Mathf.Pi/5));
    }
    yield return Deathparticle.duration;
    Deathparticle.isnt.Clear();
    collidable = true;
    foreach(RespawnAction r in Level.Tracker.GetComponents<RespawnAction>()){
      r.act(true);
    }
    spawn();
  }
  public void Die(){
    if(alive==false) return;
	  alive = false;
    AudioManager.Replay();
    Random rnd = new Random();
    int ndeath = rnd.Next(1, 4);
    playSound($"death{ndeath}");
    Add(new Coroutine(DieSequence()));
  }

  public override void Update(float dt){
    // Interact with LevelTransition objects 
    if(Inputs.reset.ConsumeBuffer())Die();
    if(!alive){
      base.Update(dt);
      Deathparticle.advance(dt);
      QueueRedraw();
      return;
    };
    foreach(IPlayerCollider pc in Level.col.CheckCollideAll<IPlayerCollider>(this)){
      pc.onPlayer(this);
      if(!alive) break;
    }

    bool oldg = grounded;
    grounded = Level.col.CheckCollideFirst<Solid>(this,wpos+Vector2.Down)!=null && speed.Y>=0;
    if(!oldg && grounded && downflag){
      speed.X *= 1.2f;
      downflag = false;
    }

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
    bool hsuc = MoveH(speed.X*dt, onCollideH);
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

    sprite.FlipH = facing==-1;
    if (!grounded) {
      animation.Play("jump");
    } else {
      if (inputX != 0) {
        if (animation.CurrentAnimation != "running") 
        animation.Play("running");
      } else {
        animation.Play("standing");
      }
    }
  }



  void onCollideV(CollisionInfo d){
    if(d.target<0) jumpControlTimer = 0;
    speed.Y=0;
    if(d.pusher!=null){
      d.pusher.collidable = true;
      int vdir = Math.Sign(d.remaining);
      for(int i=1; i<=4; i++){
        for(int hdir = -1; hdir<=1; hdir++){
          if(Level.col.CheckCollideFirst<Solid>(this, wpos+new Vector2(i*hdir, vdir))==null){
            wpos += new Vector2(i*hdir, vdir);
            if(d.remaining!=vdir){
              MoveV(d.remaining-vdir, onCollideV, d.pusher);
            }
            d.pusher.collidable = false;
            return;
          }
        }
      }
      d.pusher.collidable = false;
      Die();
    }
  }
  void onCollideH(CollisionInfo d){
    int hdir = Math.Sign(d.remaining);
    int top = d.pusher!=null || rolling?4:2;
    if(d.pusher != null) d.pusher.collidable=true;
    for(int i=1; i<=top; i++){
      for(int vdir = -1; vdir<=1; vdir+=2){
        if(Level.col.CheckCollideFirst<Solid>(this, wpos+new Vector2(hdir, i*vdir))==null){
          wpos += new Vector2(hdir, i*vdir);
          if(d.remaining!=hdir){
            MoveH(d.remaining-hdir, onCollideH, d.pusher);
          }
          goto done;
        }
      }
    }
    if(d.pusher!=null) Die();
    done:
    if(d.pusher!=null)d.pusher.collidable=false;
  }
  public override void hsquish(CollisionInfo d){
    onCollideH(d);
  }
  public override void vsquish(CollisionInfo d){
    onCollideV(d);
  }



  public override void giveLiftspeed(Vector2 v){
    v.Y = Mathf.Clamp(v.Y,-240f, 0);
    base.giveLiftspeed(v);
  }

  public override void _Draw(){
    base._Draw();
    if(grapple != null){
      DrawLine(grappleOrigin, ToLocal(grapple.wpos*Main.GLOBSCALE), Colors.Red, 2.0f);
    }
    if(!alive) Deathparticle.draw(this);
  }
  Coroutine CameraRoutine;
  IEnumerator<float?> MoveCamera(Vector2 to, Vector2 zoom, float time){
    Vector2 from = camera.Position;
    Vector2 fromzoom = camera.Zoom;
    float elapsed = 0;
    while(true){
      elapsed = Util.approach(elapsed, 1, Level.deltatime/time);
      float smooth = -Mathf.Cos(elapsed*Mathf.Pi)/2+0.5f;
      camera.Position = from*(1-smooth)+to*smooth;
      camera.Zoom = fromzoom*(1-smooth)+zoom*smooth;
      if(elapsed >=1) break;
      yield return null;
    }
    CameraRoutine = null;
  }
  public void SetCamera(Vector2 to, Vector2 zoom, float time){
    if(CameraRoutine!=null) Remove(CameraRoutine);
    Add(CameraRoutine = new Coroutine(MoveCamera(to,zoom,time)));
  }

  bool hasGrapple = true;
  const float grappleSpeed = 480;
  const float grappleBoost = 120;
  public static Vector2 grappleOrigin = new(0,-5);
  public void tryShootGrapple(){
    if(grapple == null && hasGrapple && Inputs.grapple.ConsumeBuffer()){
      Vector2 gs;
      hasRoll = true;
      hasGrapple = false;
      if(Inputs.vfacing == -1){
        gs = new Vector2(0,Inputs.vfacing);
      } else if(Inputs.hfacing ==0 && Inputs.vfacing == 1){
        gs = new Vector2(0,Inputs.vfacing);
      }else {
        //GD.Print($"Facing: {facing}");
        gs = new Vector2(Inputs.hfacing == 0?facing:Inputs.hfacing,0);
        speed -= gs*grappleBoost;
      }
      //GD.Print($"{gs} {speed+gs*grappleSpeed}");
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
  }

  private void AreaEntered(Area2D area) {
    GD.Print("Area entered: " + area.Name);
  }

  public override void _Input(InputEvent @event) {
    if (@event.IsActionPressed("interact")) {
      Conversationalist conversationalist = Level.col.CheckCollideFirst<Conversationalist>(this);
      if (conversationalist == null) {
        return;
      }
      if (_dialogic.Get("current_timeline").VariantType != Variant.Type.Nil) {
        return;
      }
      ((Node)_dialogic.Call("start", conversationalist.timeline)).ProcessMode = ProcessModeEnum.Always;
      GetTree().Paused = true;
      GetViewport().SetInputAsHandled();
    }
  }
  
  private void _onTimelineEnded() {
    // TODO: Move out of player because it needs to not be paused to run I think?
    GetTree().Paused = false;
  }
}
