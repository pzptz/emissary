using Godot;
using System;

public partial class SaveLoader : Node
{
    private static Vector2 _savedPosition;
    private static bool _shouldLoadSave;
    
    // Called when the node enters the scene tree for the first time
    public override void _Ready()
    {
        GD.Print("SaveLoader singleton initialized");
    }
    
    public static void SetSavedPosition(Vector2 position)
    {
        _savedPosition = position;
        _shouldLoadSave = true;
        GD.Print($"SaveLoader: Saved position set to {_savedPosition}");
    }
    
    public static Vector2 GetSavedPosition()
    {
        return _savedPosition;
    }
    
    public static bool ShouldLoadSave()
    {
        return _shouldLoadSave;
    }
    
    public static void ClearSaveFlag()
    {
        _shouldLoadSave = false;
        GD.Print("SaveLoader: Save flag cleared");
    }
}
