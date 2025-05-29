using Godot;
using System;
using System.Collections.Generic;

public partial class SignalBus : Node
{
    private static SignalBus _instance;

    [Signal]
    public delegate void PlayerDeathEventHandler();
    [Signal]
    public delegate void CheckpointChangedEventHandler(Player p);

    // In case this gets used for more events - feel free to edit
    [Signal]
    public delegate void CustomEventEventHandler(string eventName, Godot.Collections.Dictionary data);
    
    public override void _Ready()
    {
        _instance = this;
    }
    
    public static SignalBus Instance
    {
        get
        {
            if (_instance == null)
            {
                GD.PrintErr("SignalBus instance is null! Make sure it's added as an AutoLoad.");
            }
            return _instance;
        }
    }

    public void EmitPlayerDeath()
    {
        EmitSignal(SignalName.PlayerDeath);
    }
    
    // In case this gets used for more events - feel free to edit
    public void EmitCustomEvent(string eventName, Godot.Collections.Dictionary data = null)
    {
        if (data == null) data = new Godot.Collections.Dictionary();
        EmitSignal(SignalName.CustomEvent, eventName, data);
    }
    
    public static Error SafeConnect(StringName signal, Callable callable)
    {
        if (Instance == null) return Error.Failed;
        
        if (!Instance.IsConnected(signal, callable))
        {
            return Instance.Connect(signal, callable);
        }
        
        return Error.Ok;
    }
    
    public static void SafeDisconnect(StringName signal, Callable callable)
    {
        if (Instance == null) return;
        
        if (Instance.IsConnected(signal, callable))
        {
            Instance.Disconnect(signal, callable);
        }
    }
}
