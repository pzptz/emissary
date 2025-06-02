using Godot;
using System;

public partial class PauseMenu : Control
{
    [Export]
    public PackedScene mainMenuScene = GD.Load<PackedScene>("res://src/ui/main_menu.tscn");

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
        GetTree().Paused = false;
        Visible = false;
        
        // Try to notify Main.instance if it exists
        if (Main.instance != null)
        {
            Main.instance.SetPaused(false);
        }
        
        AudioManager.PlaySfx("click.wav");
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

        AudioManager.Replay();
    }

    private void OnChangeMappingPressed()
    {
        // Slide to mapping screen
        var tween = GetTree().CreateTween();
        tween.TweenProperty(_optionsScreen, "anchor_right", GetLocation(mappingIndex, optionsIndex), Duration).FromCurrent();
        tween.TweenProperty(_mappingScreen, "anchor_right", GetLocation(mappingIndex, mappingIndex), Duration).FromCurrent();
    }

    private void OnSavePressed()
    {
        GD.Print("OnSavePressed called");
        
        if (Main.instance != null)
        {
            // Get the current scene name
            string currentSceneName = GetTree().CurrentScene.Name;
            GD.Print($"Current scene name: {currentSceneName}");
            
            // Find the player node in the scene
            var playerNodes = GetTree().GetNodesInGroup("Player");
            GD.Print($"Found {playerNodes.Count} player nodes in group 'Player'");
            
            if (playerNodes != null && playerNodes.Count > 0)
            {
                var player = playerNodes[0] as Node2D;
                if (player != null)
                {
                    GD.Print($"Found player at position: {player.GlobalPosition}");
                    
                    // Try to find the SaveManager - use the Main.instance to access it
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
                        saveManager.SaveGame(currentSceneName, player.GlobalPosition);
                        GD.Print($"Game saved: Level {currentSceneName}, Position {player.GlobalPosition}");
                        
                        // Show a custom notification directly instead of using NotificationManager
                        ShowSaveNotification($"Game saved: Level {currentSceneName}");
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
                
                // Try to find the player by name as a fallback
                var playerByName = GetTree().Root.FindChild("Player", true, false);
                if (playerByName != null && playerByName is Node2D playerNode)
                {
                    GD.Print($"Found player by name at position: {playerNode.GlobalPosition}");
                    
                    SaveManager saveManager = GetTree().Root.GetNode<SaveManager>("SaveManager");
                    if (saveManager != null)
                    {
                        saveManager.SaveGame(currentSceneName, playerNode.GlobalPosition);
                        GD.Print($"Game saved: Level {currentSceneName}, Position {playerNode.GlobalPosition}");
                        
                        // Show a custom notification directly instead of using NotificationManager
                        ShowSaveNotification($"Game saved: Level {currentSceneName}");
                    }
                }
                else
                {
                    GD.PrintErr("Could not find player by name either!");
                }
            }
        }
        else
        {
            GD.PrintErr("Main.instance is null!");
        }
        
        AudioManager.PlaySfx("click.wav");
    }

    private void OnMainMenuPressed()
    {
        GD.Print($"Changing to scene: {mainMenuScene.ResourcePath}");
        GetTree().Paused = false;
        AudioManager.PlaySfx("click.wav");
        GetTree().ChangeSceneToFile(mainMenuScene.ResourcePath);
    }
    
    // Method to show a save notification directly without using NotificationManager
    private void ShowSaveNotification(string message)
    {
        try
        {
            GD.Print($"ShowSaveNotification called with message: {message}");
            
            // Create a CanvasLayer to ensure the notification displays on top
            var canvasLayer = new CanvasLayer();
            canvasLayer.Name = "SaveNotificationLayer";
            canvasLayer.Layer = 100; // High layer to be on top
            AddChild(canvasLayer);
            GD.Print("CanvasLayer added to scene tree");
            
            // Create a colored panel background for better visibility
            var panel = new Panel();
            panel.Size = new Vector2(400, 60);
            panel.Position = new Vector2(GetViewport().GetVisibleRect().Size.X / 2 - 200, 50);
            panel.Modulate = new Color(0, 0, 0, 0.7f); // Semi-transparent black background
            canvasLayer.AddChild(panel);
            
            // Create a new notification label
            var label = new Label();
            label.Name = "SaveNotificationLabel";
            label.Text = message;
            label.HorizontalAlignment = HorizontalAlignment.Center;
            label.VerticalAlignment = VerticalAlignment.Center;
            label.Size = panel.Size;
            label.Position = panel.Position;
            label.Modulate = new Color(1, 1, 1, 0); // Start invisible
            
            // Use a larger font size and bold text
            var fontSetting = new LabelSettings();
            fontSetting.FontSize = 20;
            label.LabelSettings = fontSetting;
            
            canvasLayer.AddChild(label);
            GD.Print("Label added to CanvasLayer");
            
            // Fade in with a slight delay to ensure UI is ready
            GetTree().CreateTimer(0.1f).Timeout += () => {
                if (IsInstanceValid(label) && IsInstanceValid(panel))
                {
                    // Fade in
                    var tween = CreateTween();
                    tween.TweenProperty(panel, "modulate:a", 0.7f, 0.5f);
                    tween.Parallel().TweenProperty(label, "modulate", new Color(1, 1, 1, 1), 0.5f);
                    
                    // Wait
                    tween.TweenInterval(2.0f);
                    
                    // Fade out and remove
                    tween.TweenProperty(panel, "modulate:a", 0f, 0.5f);
                    tween.Parallel().TweenProperty(label, "modulate", new Color(1, 1, 1, 0), 0.5f);
                    tween.TweenCallback(Callable.From(() => {
                        if (IsInstanceValid(canvasLayer))
                        {
                            GD.Print("Removing notification CanvasLayer");
                            canvasLayer.QueueFree();
                        }
                    }));
                }
            };
        }
        catch (Exception ex)
        {
            GD.PrintErr($"Error in ShowSaveNotification: {ex.Message}");
            GD.PrintErr($"Stack trace: {ex.StackTrace}");
        }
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
