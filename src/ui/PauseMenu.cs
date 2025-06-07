using Godot;
using System.Threading.Tasks;
using System;

public partial class PauseMenu : Control
{
    [Export]
    public PackedScene mainMenuScene;

    private Control _optionsScreen;
    private Control _mappingScreen;
    
    // Volume sliders
    private HSlider _volSlider;
    private HSlider _sfxSlider;
    
    // Animation Settings
    private const float Duration = 0.2f;
    private const int optionsIndex = 0;
    private const int mappingIndex = 1;

    public override void _Ready()
    {
        if (mainMenuScene == null)
        {
            mainMenuScene = GD.Load<PackedScene>("res://src/ui/main_menu.tscn");
        }
        
        _optionsScreen = GetNode<Control>("OptionsScreen");
        _mappingScreen = GetNode<Control>("MappingScreen");
        
        // Get references to the volume sliders
        _volSlider = GetNode<HSlider>("OptionsScreen/Vol");
        _sfxSlider = GetNode<HSlider>("OptionsScreen/SFX");
        
        // Connect slider signals
        _volSlider.ValueChanged += OnVolSliderChanged;
        _sfxSlider.ValueChanged += OnSfxSliderChanged;
        InitializeSliderValues();
    }

    private void InitializeSliderValues()
    {
        // Get current volume levels from AudioManager
        float musicVolumeDb = AudioManager.GetMusicVolume();
        float sfxVolumeDb = AudioManager.GetSfxVolume();
        
        // Convert dB to linear scale for the slider (0-100 range)
        float musicVolumeLinear = Mathf.DbToLinear(musicVolumeDb);
        float sfxVolumeLinear = Mathf.DbToLinear(sfxVolumeDb);
        
        // Set slider values (assuming slider range 0-100)
        _volSlider.Value = musicVolumeLinear * 100;
        _sfxSlider.Value = sfxVolumeLinear * 100;
    }

    private void OnVolSliderChanged(double value)
    {
        // Convert slider value (0-100) to linear (0.0-1.0)
        float volumeLinear = (float)value / 100.0f;
        float volumeDb = Mathf.LinearToDb(volumeLinear);
        AudioManager.SetMusicVolume(volumeDb);
    }

    private void OnSfxSliderChanged(double value)
    {
        // Convert slider value (0-100) to linear (0.0-1.0)
        float volumeLinear = (float)value / 100.0f;
        float volumeDb = Mathf.LinearToDb(volumeLinear);
        AudioManager.SetSfxVolume(volumeDb);
    }

    private void OnResumePressed()
    {
        AudioManager.PlaySfx("unpause.wav");

        GetTree().Paused = false;
        Visible = false;
        
        // Try to notify Main.instance if it exists
        if (Main.instance != null)
        {
            Main.instance.SetPaused(false);
        }
    }

    private void OnRestartPressed()
    {
        GetTree().Paused = false;
        Visible = false;
        
        if (Main.instance != null)
        {
            Main.instance.SetPaused(false);
        }
        
        SignalBus.Instance?.EmitPlayerDeath();
    }

    private void OnChangeMappingPressed()
    {
        // Slide to mapping screen
        var tween = GetTree().CreateTween();
        tween.TweenProperty(_optionsScreen, "anchor_right", GetLocation(mappingIndex, optionsIndex), Duration).FromCurrent();
        tween.TweenProperty(_mappingScreen, "anchor_right", GetLocation(mappingIndex, mappingIndex), Duration).FromCurrent();
    }

    // Combined Save + Main Menu method
    private async void OnMainMenuPressed()
    {
        GD.Print("OnMainMenuPressed called - Saving game before returning to main menu");
        
        // First, perform the save operation
        SaveGame();
        
        // Then immediately go to main menu (no delay)
        AudioManager.PlaySfx("click.wav");
        
        if (GameManager.Instance != null)
        {
            Visible = false;
            
            var transitionScreen = Main.instance?.GetNodeOrNull<TransitionScreen>("TransitionScreen");
            if (transitionScreen != null)
            {
                transitionScreen.Transition();
                await ToSignal(transitionScreen, TransitionScreen.SignalName.OnTransitionFinished);
            }
            
            GameManager.Instance.ShowMainMenu();
            AudioManager.PlayMusic();
        }
        else
        {
            GD.PrintErr("bad bad bad bad GameManager is null");
        }
    }

    private bool SaveGame()
    {
        GD.Print("SaveGame called");
        
        if (Main.instance != null)
        {
            // Instead of getting the current scene path, get the actual level path
            string currentLevelPath = GetCurrentLevelPath();
            GD.Print($"Current level path: {currentLevelPath}");
            
            // Find the player node in the scene
            var playerNodes = GetTree().GetNodesInGroup("Player");
            GD.Print($"Found {playerNodes.Count} player nodes in group 'Player'");
            
            if (playerNodes != null && playerNodes.Count > 0)
            {
                var player = playerNodes[0] as Node2D;
                if (player != null)
                {
                    Vector2 unscaledPosition = player.GlobalPosition / Main.GLOBSCALE;
                    GD.Print($"Found player at scaled position: {player.GlobalPosition}");
                    GD.Print($"Unscaled position to save: {unscaledPosition}");
                    
                    // Try to find the SaveManager
                    SaveManager saveManager = null;
                    try
                    {
                        // First try to get it directly from the scene tree
                        var saveManagerNode = GetTree().Root.FindChild("SaveManager", true, false);
                        if (saveManagerNode != null)
                        {
                            saveManager = saveManagerNode as SaveManager;
                            GD.Print($"SaveManager found via FindChild: {saveManager != null}");
                        }
                        else
                        {
                            // If that fails, try to create a new one
                            GD.Print("SaveManager not found, creating a new one");
                            saveManager = new SaveManager();
                            saveManager.Name = "SaveManager";
                            GetTree().Root.AddChild(saveManager);
                            GD.Print("New SaveManager created and added to the scene");
                        }
                    }
                    catch (Exception e)
                    {
                        GD.PrintErr($"Error finding/creating SaveManager: {e.Message}");
                    }
                    
                    if (saveManager != null)
                    {
                        saveManager.SaveGame(currentLevelPath, unscaledPosition); // Save unscaled position
                        GD.Print($"Game saved: Level path {currentLevelPath}, Position {unscaledPosition}");
                        return true;
                    }
                    else
                    {
                        GD.PrintErr("SaveManager is null, cannot save game!");
                    }
                }
                else
                {
                    GD.PrintErr("Player node is not a Node2D!");
                }
            }
            else
            {
                GD.PrintErr("No player nodes found in group 'Player'!");
            }
        }
        else
        {
            GD.PrintErr("Main.instance is null!");
        }
        
        return false; // Save failed
    }

    // Add this new method to get the actual level path
    private string GetCurrentLevelPath()
    {
        // Try to get the current level from Main.instance
        if (Main.instance != null)
        {
            // Get the Gameplay node
            var gameplay = Main.instance.GetNode("Gameplay");
            if (gameplay != null && gameplay.GetChildCount() > 0)
            {
                // Get the current level (should be the first child of Gameplay)
                var currentLevel = gameplay.GetChild(0);
                if (currentLevel != null)
                {
                    // Try to get the scene file path from the level
                    string scenePath = currentLevel.SceneFilePath;
                    if (!string.IsNullOrEmpty(scenePath))
                    {
                        GD.Print($"Found current level path: {scenePath}");
                        return scenePath;
                    }
                }
            }
        }
        
        // Fallback to the main scene path if we can't determine the level
        GD.PrintErr("Could not determine current level path, using main scene as fallback");
        return GetTree().CurrentScene.SceneFilePath;
    }

    private void OnMappingBackPressed()
    {
        // Slide back to options from mapping
        var tween = GetTree().CreateTween();
        tween.TweenProperty(_optionsScreen, "anchor_left", GetLocation(optionsIndex, optionsIndex), Duration).FromCurrent();
        tween.TweenProperty(_mappingScreen, "anchor_left", GetLocation(optionsIndex, mappingIndex), Duration).FromCurrent();
    }

    private float GetLocation(int targetIndex, int currentIndex) 
    {
        return 0.5f + currentIndex - targetIndex;
    }
}
