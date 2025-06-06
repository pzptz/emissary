using Godot;
using System;

[GlobalClass]
public partial class SaveManager : Node
{
    private Node _dialogic;
    private const string SAVE_FILE_NAME = "save_data.dat";
    private string _fullSavePath;
    
    // Check if save file exists
    public bool HasSaveFile
    {
        get
        {
            string realPath = GetSaveFilePath();
            GD.Print($"Checking if save file exists at: {realPath}");
            bool exists = System.IO.File.Exists(realPath);
            GD.Print($"Save file exists: {exists}");
            return exists;
        }
    }

    public override void _Ready()
    {
        // Get the full path to the save file
        _fullSavePath = GetSaveFilePath();
        GD.Print($"Save file path initialized: {_fullSavePath}");
    }
    
    // Get the actual file system path for the save file
    private string GetSaveFilePath()
    {
        return System.IO.Path.Combine(OS.GetUserDataDir(), SAVE_FILE_NAME);
    }

    // Save the game state
    public void SaveGame(string levelPath, Vector2 playerPosition)
    {
        GD.Print($"SaveManager.SaveGame called with level path: {levelPath}, position: {playerPosition}");
        GD.Print($"Save file path: {GetSaveFilePath()}");

        try
        {
            _dialogic = GetNode("/root/Dialogic");
            // Create a ConfigFile which is easier to work with than JSON
            var config = new ConfigFile();
            
                    // Depending on the state of the visited anna flag we need either our first child or our second child enabled
        GodotObject dialogicVariables = (GodotObject)_dialogic.Get("VAR");
        bool talkedToAnna = (bool)dialogicVariables.Call("get_variable", "talked_to_anna");

            // Store the level path and player position
            config.SetValue("SaveData", "LevelPath", levelPath);
            config.SetValue("SaveData", "PlayerPositionX", playerPosition.X);
            config.SetValue("SaveData", "PlayerPositionY", playerPosition.Y);
            config.SetValue("SaveData", "TalkedToAnna", talkedToAnna);
            
            // Save to file - use the actual file system path
            string savePath = GetSaveFilePath();
            Error err = config.Save(savePath);
            if (err != Error.Ok)
            {
                GD.PrintErr($"Failed to save game: {err}");
                return;
            }
            
            GD.Print($"Game saved successfully: Level path {levelPath}, Position {playerPosition}");
            GD.Print($"HasSaveFile after save: {HasSaveFile}");
            AudioManager.PlaySfx("click.wav");
            
            // No longer using NotificationManager for notifications
            // The notification is now handled by PauseMenu.ShowSaveNotification
            GD.Print("Game saved: Level path " + levelPath + ", Position " + playerPosition);
        }
        catch (Exception e)
        {
            GD.PrintErr($"Error saving game: {e.Message}");
        }
    }

    // Load the game state
    public SaveData LoadGame()
    {
        if (!HasSaveFile)
        {
            GD.Print("No save file found!");
            return null;
        }

        try
        {
            // Load the ConfigFile
            var config = new ConfigFile();
            string savePath = GetSaveFilePath();
            Error err = config.Load(savePath);
            
            if (err != Error.Ok)
            {
                GD.PrintErr($"Failed to load save file: {err}");
                return null;
            }
            
            // Get the saved values
            string levelPath = config.GetValue("SaveData", "LevelPath", "").AsString();
            float posX = (float)config.GetValue("SaveData", "PlayerPositionX", 0.0f).AsDouble();
            float posY = (float)config.GetValue("SaveData", "PlayerPositionY", 0.0f).AsDouble();
            bool talkedToAnna = (bool)config.GetValue("SaveData", "TalkedToAnna", false).AsBool(); 

            
            GD.Print($"Game loaded successfully: Level path {levelPath}, Position ({posX}, {posY})");
            
            return new SaveData
            {
                LevelPath = levelPath,
                PlayerPosition = new Vector2(posX, posY),
                TalkedToAnna = talkedToAnna
            };
        }
        catch (Exception e)
        {
            GD.PrintErr($"Error loading save file: {e.Message}");
            return null;
        }
    }
}

// Class to hold save data
public class SaveData
{
    public string LevelPath { get; set; }
    public Vector2 PlayerPosition { get; set; }
    public bool TalkedToAnna { get; set; } 

}
