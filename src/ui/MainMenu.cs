using Godot;
using System;

public partial class MainMenu : Control
{
    private Node _dialogic;
    [Export]
    public PackedScene PlayScene;

    private Control _mainScreen;
    private Control _optionsScreen;
    private Control _mappingScreen;
    
    // Volume sliders
    private HSlider _volSlider;
    private HSlider _sfxSlider;

    // Animation Settings
    private const float Duration = 0.2f;
    private const int mainIndex = 0;
    private const int optionsIndex = 1;
    private const int mappingIndex = 2;

    private Button _loadSaveButton;

    public override void _Ready()
    {
        _dialogic = GetNode("/root/Dialogic");

        _mainScreen = GetNode<Control>("MainScreen");
        _optionsScreen = GetNode<Control>("./OptionsScreen");
        _mappingScreen = GetNode<Control>("./MappingScreen");
        
        // Get references to the volume sliders
        _volSlider = GetNode<HSlider>("./OptionsScreen/Vol");
        _sfxSlider = GetNode<HSlider>("./OptionsScreen/SFX");
        
        // Connect slider signals
        _volSlider.ValueChanged += OnVolSliderChanged;
        _sfxSlider.ValueChanged += OnSfxSliderChanged;
        
        // Initialize slider values from current audio settings
        InitializeSliderValues();

        // Play background music
        AudioManager.PlayMusic();

        // Set fullscreen mode
        DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
        
        // Get reference to the Load Save button and check if save exists
        try
        {
            // Try different possible paths for the load save button
            if (HasNode("MainScreen/Buttons/load Save"))
            {
                _loadSaveButton = GetNode<Button>("MainScreen/Buttons/load Save");
                GD.Print("Found load save button at MainScreen/Buttons/load Save");
            }
            else if (HasNode("MainScreen/load Save"))
            {
                _loadSaveButton = GetNode<Button>("MainScreen/load Save");
                GD.Print("Found load save button at MainScreen/load Save");
            }
            else if (HasNode("load Save"))
            {
                _loadSaveButton = GetNode<Button>("load Save");
                GD.Print("Found load save button at load Save");
            }
            else
            {
                // Print all children to help find the button
                GD.Print("Listing all children to find the load save button:");
                foreach (var child in GetChildren())
                {
                    GD.Print($"Child: {child.Name} (Type: {child.GetType()})");
                    
                    // If it's a container, list its children too
                    if (child is Container container)
                    {
                        foreach (var containerChild in container.GetChildren())
                        {
                            GD.Print($"  - {containerChild.Name} (Type: {containerChild.GetType()})");
                            
                            // If this is also a container, go one level deeper
                            if (containerChild is Container subContainer)
                            {
                                foreach (var subChild in subContainer.GetChildren())
                                {
                                    GD.Print($"    -- {subChild.Name} (Type: {subChild.GetType()})");
                                }
                            }
                        }
                    }
                }
                
                // Try to find any Button nodes
                var buttons = new Godot.Collections.Array<Node>();
                FindNodesOfType<Button>(this, ref buttons);
                GD.Print($"Found {buttons.Count} buttons in the scene:");
                foreach (var btn in buttons)
                {
                    GD.Print($"Button: {btn.Name} at path: {btn.GetPath()}");
                    
                    // Try to find a button with a name containing "load" or "save"
                    if (btn.Name.ToString().ToLower().Contains("load") || 
                        btn.Name.ToString().ToLower().Contains("save"))
                    {
                        _loadSaveButton = btn as Button;
                        GD.Print($"Found potential load save button: {btn.Name}");
                        break;
                    }
                }
                
                if (_loadSaveButton == null)
                {
                    GD.PrintErr("Could not find load save button!");
                }
            }
            
            if (_loadSaveButton != null)
            {
                // Check if there's a save file
                SaveManager saveManager = null;
                var saveManagerNode = GetTree().Root.FindChild("SaveManager", true, false);
                if (saveManagerNode != null)
                {
                    saveManager = saveManagerNode as SaveManager;
                }
                
                if (saveManager != null)
                {
                    // Enable or disable the button based on whether a save file exists
                    bool hasSaveFile = saveManager.HasSaveFile;
                    GD.Print($"Save file exists: {hasSaveFile}");
                    _loadSaveButton.Disabled = !hasSaveFile;
                    
                    if (!hasSaveFile)
                    {
                        // Make the button appear disabled visually
                        _loadSaveButton.Modulate = new Color(0.5f, 0.5f, 0.5f, 0.5f);
                    }
                }
            }
        }
        catch (Exception e)
        {
            GD.PrintErr($"Error setting up load save button: {e.Message}");
        }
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

    private async void OnPlayPressed()
    {
        AudioManager.PlaySfx("click.wav");
        
        if (GameManager.Instance != null)
        {
            // Reset Dialogic variable for Anna
            Node dialogic = GetNode("/root/Dialogic");
            if (dialogic != null)
            {
                GodotObject dialogicVariables = (GodotObject)dialogic.Get("VAR");
                dialogicVariables.Call("set_variable", "talked_to_anna", false);
            }
            else
            {
                GD.PrintErr("bad bad bad bad Dialogic not found");
            }

            // Load the first level scene
            Visible = false;
            var firstLevelScene = GD.Load<PackedScene>("res://levels/level0.tscn");
            await GameManager.Instance.LoadLevel(firstLevelScene, "default_spawn");
        }
        else
        {
            GD.PrintErr("bad bad bad bad GameManager is null");
        }
    }

    private async void OnLoadSavePressed()
    {
        GD.Print("OnLoadSavePressed called");
        var saveManager = new SaveManager();
        if (saveManager.HasSaveFile)
        {
            GD.Print("Save file found, loading data");
            var saveData = saveManager.LoadGame();
            if (saveData != null)
            {
                // Set Dialogic variables
                GodotObject dialogicVariables = (GodotObject)_dialogic.Get("VAR");
                dialogicVariables.Call("set_variable", "talked_to_anna", saveData.TalkedToAnna);
                
                // Set LevelTransition variables 
                LevelTransition.savedPlayerPosition = saveData.PlayerPosition;
                LevelTransition.loadFromSave = true;
                
                GD.Print($"Loaded save data: Level path {saveData.LevelPath}, Position {saveData.PlayerPosition}");
                GD.Print($"Set LevelTransition.savedPlayerPosition = {saveData.PlayerPosition}");
                GD.Print($"Set LevelTransition.loadFromSave = {LevelTransition.loadFromSave}");
                
                AudioManager.PlaySfx("click.wav");
                
                // Load the saved level using GameManager
                if (!string.IsNullOrEmpty(saveData.LevelPath) && GameManager.Instance != null)
                {
                    // Load the level scene
                    var levelScene = ResourceLoader.Load<PackedScene>(saveData.LevelPath);
                    if (levelScene != null)
                    {
                        // Hide the main menu
                        Visible = false;
                        
                        // Load the level through GameManager (which will create/show Main)
                        await GameManager.Instance.LoadLevel(levelScene);
                    }
                    else
                    {
                        GD.PrintErr($"Failed to load level scene: {saveData.LevelPath}");
                    }
                }
                else
                {
                    GD.PrintErr("Saved LevelPath is empty or GameManager is null!");
                }
            }
            else
            {
                GD.PrintErr("Failed to load save data");
            }
        }
        else
        {
            GD.Print("No save file found");
        }
    }

    private void OnOptionsPressed()
    {
        // Slide to options
        var tween = GetTree().CreateTween().SetParallel(true);
        tween.TweenProperty(_mainScreen, "anchor_right", GetLocation(optionsIndex, mainIndex), Duration).FromCurrent();
        tween.TweenProperty(_optionsScreen, "anchor_right", GetLocation(optionsIndex, optionsIndex), Duration).FromCurrent();
        tween.TweenProperty(_mappingScreen, "anchor_right", GetLocation(optionsIndex, mappingIndex), Duration).FromCurrent();
        AudioManager.PlaySfx("click.wav");
    }

    private void OnQuitPressed()
    {
        GetTree().Quit();
    }
    
    // Helper method to find all nodes of a specific type
    private void FindNodesOfType<T>(Node root, ref Godot.Collections.Array<Node> result) where T : Node
    {
        foreach (var child in root.GetChildren())
        {
            if (child is T)
            {
                result.Add(child);
            }
            
            FindNodesOfType<T>(child, ref result);
        }
    }

    private void OnOptionsBackPressed()
    {
        var tween = GetTree().CreateTween().SetParallel(true);
        tween.TweenProperty(_mainScreen, "anchor_left", GetLocation(mainIndex, mainIndex), Duration).FromCurrent();
        tween.TweenProperty(_optionsScreen, "anchor_left", GetLocation(mainIndex, optionsIndex), Duration).FromCurrent();
        tween.TweenProperty(_mappingScreen, "anchor_left", GetLocation(mainIndex, mappingIndex), Duration).FromCurrent();
        AudioManager.PlaySfx("click.wav");
    }

    private void OnMappingBackPressed()
    {
        var tween = GetTree().CreateTween().SetParallel(true);
        tween.TweenProperty(_mainScreen, "anchor_left", GetLocation(optionsIndex, mainIndex), Duration).FromCurrent();
        tween.TweenProperty(_optionsScreen, "anchor_left", GetLocation(optionsIndex, optionsIndex), Duration).FromCurrent();
        tween.TweenProperty(_mappingScreen, "anchor_left", GetLocation(optionsIndex, mappingIndex), Duration).FromCurrent();
        AudioManager.PlaySfx("click.wav");
    }

    private void OnChangeMappingPressed()
    {
        var tween = GetTree().CreateTween().SetParallel(true);
        tween.TweenProperty(_mainScreen, "anchor_right", GetLocation(mappingIndex, mainIndex), Duration).FromCurrent();
        tween.TweenProperty(_optionsScreen, "anchor_right", GetLocation(mappingIndex, optionsIndex), Duration).FromCurrent();
        tween.TweenProperty(_mappingScreen, "anchor_right", GetLocation(mappingIndex, mappingIndex), Duration).FromCurrent();
        AudioManager.PlaySfx("click.wav");
    }

    private float GetLocation(int targetIndex, int currentIndex) 
    {
        return 0.5f + currentIndex - targetIndex;
    }
}
