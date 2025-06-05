using Godot;

public partial class MainMenu : Control
{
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

    public override void _Ready()
    {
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
        AudioManager.PlayMusic("test.wav", true);

        // Set fullscreen mode
        DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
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
            Visible = false;
            QueueFree();
            
            var firstLevelScene = GD.Load<PackedScene>("res://levels/level0.tscn");
            await GameManager.Instance.LoadLevel(firstLevelScene, "default_spawn");
        }
        else
        {
            GetTree().ChangeSceneToFile(PlayScene.ResourcePath);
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
