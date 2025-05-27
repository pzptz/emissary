using Godot;

public partial class PauseMenu : Control
{
    private Control _optionsScreen;
    private Control _mappingScreen;
    
    // Volume sliders
    private HSlider _volSlider;
    private HSlider _sfxSlider;
    
    private bool _isPaused = false;

    // Animation Settings
    private const float Duration = 0.2f;

    public override void _Ready()
    {
        _optionsScreen = GetNode<Control>("./OptionsScreen");
        _mappingScreen = GetNode<Control>("./MappingScreen");
        
        // Get references to the volume sliders
        _volSlider = GetNode<HSlider>("./OptionsScreen/Vol");
        _sfxSlider = GetNode<HSlider>("./OptionsScreen/SFX");
        
        // Connect slider signals
        _volSlider.ValueChanged += OnVolSliderChanged;
        _sfxSlider.ValueChanged += OnSfxSliderChanged;
        
        // Initialize slider values
        InitializeSliderValues();
        
        // CHANGE THIS: Use WhenPaused instead of Always
        ProcessMode = ProcessModeEnum.WhenPaused;
        
        // Start hidden
        Visible = false;
    }
    
    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("ui_cancel")) // Escape key
        {
            TogglePause();
        }
    }
    
    private void TogglePause()
    {
        _isPaused = !_isPaused;
        
        if (_isPaused)
        {
            GD.Print("Pausing game");
            // Pause the game
            GetTree().Paused = true;
            Visible = true;
            
            // Show options screen by default
            _optionsScreen.Visible = true;
            _mappingScreen.Visible = false;
        }
        else
        {
            GD.Print("Resuming game");
            // Resume the game
            GetTree().Paused = false;
            Visible = false;
        }
    }
    
    private void InitializeSliderValues()
    {
        // Get current volumes from AudioManager
        float musicVolumeLinear = Mathf.DbToLinear(-15.0f);
        float sfxVolumeLinear = Mathf.DbToLinear(-12.5f);
        
        _volSlider.Value = musicVolumeLinear * 100;
        _sfxSlider.Value = sfxVolumeLinear * 100;
    }

    private void OnVolSliderChanged(double value)
    {
        float volumeLinear = (float)value / 100.0f;
        float volumeDb = Mathf.LinearToDb(volumeLinear);
        AudioManager.SetMusicVolume(volumeDb);
    }

    private void OnSfxSliderChanged(double value)
    {
        float volumeLinear = (float)value / 100.0f;
        float volumeDb = Mathf.LinearToDb(volumeLinear);
        AudioManager.SetSfxVolume(volumeDb);
    }
    
    // Called when back button is pressed in mapping
    private void OnMappingBackPressed()
    {
        // Go back to options screen
        _optionsScreen.Visible = true;
        _mappingScreen.Visible = false;
    }
    
    private void OnChangeMappingPressed()
    {
        // Show mapping screen
        _optionsScreen.Visible = false;
        _mappingScreen.Visible = true;
    }

    private void OnResumePressed()
    {
        TogglePause();
    }

    private void OnQuitToMenuPressed()
    {
        GetTree().Paused = false;
        GetTree().ChangeSceneToFile("res://MainMenu.tscn");
    }
}
