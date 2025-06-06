using Godot;
using System;

[GlobalClass]
public partial class GlobalScript : Node
{
    // Static instance for singleton pattern
    private static GlobalScript _instance;
    public static GlobalScript Instance => _instance;
    
    // Save data properties
    private SaveData _currentSaveData;
    public bool HasSaveData => _currentSaveData != null;
    
    public override void _Ready()
    {
        if (_instance == null)
        {
            _instance = this;
            // Make this node persist between scene changes
            ProcessMode = ProcessModeEnum.Always;
        }
        else if (_instance != this)
        {
            // If we already have an instance, remove this one
            QueueFree();
        }
    }
    
    public void SetSaveData(SaveData saveData)
    {
        _currentSaveData = saveData;
        GD.Print($"GlobalScript: Save data set - Level path: {saveData.LevelPath}, Position: {saveData.PlayerPosition}");
    }
    
    public SaveData GetSaveData()
    {
        return _currentSaveData;
    }
    
    public void ClearSaveData()
    {
        _currentSaveData = null;
        GD.Print("GlobalScript: Save data cleared");
    }
}
