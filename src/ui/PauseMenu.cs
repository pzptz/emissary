using Godot;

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
        
        // Make sure screens don't block mouse input
        _optionsScreen.MouseFilter = Control.MouseFilterEnum.Ignore;
        _mappingScreen.MouseFilter = Control.MouseFilterEnum.Ignore;
        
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
        // Get current music volume from AudioManager (default is -15.0f)
        // Convert dB to linear scale and then to slider range (0-100)
        float musicVolumeLinear = Mathf.DbToLinear(-15.0f);
        float sfxVolumeLinear = Mathf.DbToLinear(-12.5f);
        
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
        if (Main.instance != null)
        {
            Main.instance.SetPaused(false);
        }
        else
        {
            // Fallback if instance is not available
            GetTree().Paused = false;
            Visible = false;
        }
        // AudioManager.PlaySfx("click.wav");
    }

    private void OnRestartPressed()
    {
        GetTree().Paused = false;
        GetTree().ReloadCurrentScene();
        AudioManager.Replay();
    }

    private void OnChangeMappingPressed()
    {
        // Slide to mapping screen
        var tween = GetTree().CreateTween();
        tween.TweenProperty(_optionsScreen, "anchor_right", GetLocation(mappingIndex, optionsIndex), Duration).FromCurrent();
        tween.TweenProperty(_mappingScreen, "anchor_right", GetLocation(mappingIndex, mappingIndex), Duration).FromCurrent();
    }

    private void OnMainMenuPressed()
    {
        GD.Print($"Changing to scene: {mainMenuScene.ResourcePath}");
        //GetTree().Paused = false;
        GetTree().ChangeSceneToFile(mainMenuScene.ResourcePath);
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
