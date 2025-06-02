using Godot;
using System;

[GlobalClass]
public partial class SaveManager : Node
{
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
    public void SaveGame(string levelName, Vector2 playerPosition)
    {
        GD.Print($"SaveManager.SaveGame called with level: {levelName}, position: {playerPosition}");
        GD.Print($"Save file path: {GetSaveFilePath()}");

        try
        {
            // Create a ConfigFile which is easier to work with than JSON
            var config = new ConfigFile();
            
            // Store the level name and player position
            config.SetValue("SaveData", "LevelName", levelName);
            config.SetValue("SaveData", "PlayerPositionX", playerPosition.X);
            config.SetValue("SaveData", "PlayerPositionY", playerPosition.Y);
            
            // Save to file - use the actual file system path
            string savePath = GetSaveFilePath();
            Error err = config.Save(savePath);
            if (err != Error.Ok)
            {
                GD.PrintErr($"Failed to save game: {err}");
                return;
            }
            
            GD.Print($"Game saved successfully: Level {levelName}, Position {playerPosition}");
            GD.Print($"HasSaveFile after save: {HasSaveFile}");
            AudioManager.PlaySfx("click.wav");
            
            // No longer using NotificationManager for notifications
            // The notification is now handled by PauseMenu.ShowSaveNotification
            GD.Print("Game saved: Level " + levelName + ", Position " + playerPosition);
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
            string levelName = config.GetValue("SaveData", "LevelName", "").AsString();
            float posX = (float)config.GetValue("SaveData", "PlayerPositionX", 0.0f).AsDouble();
            float posY = (float)config.GetValue("SaveData", "PlayerPositionY", 0.0f).AsDouble();
            
            GD.Print($"Game loaded successfully: Level {levelName}, Position ({posX}, {posY})");
            
            return new SaveData
            {
                LevelName = levelName,
                PlayerPosition = new Vector2(posX, posY)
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
    public string LevelName { get; set; }
    public Vector2 PlayerPosition { get; set; }
}
