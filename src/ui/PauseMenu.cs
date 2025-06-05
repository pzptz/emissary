using Godot;
using System.Threading.Tasks;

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

    private async void OnMainMenuPressed()
    {
        AudioManager.PlaySfx("click.wav");
        
        // Fade out the pause menu
        var tween = GetTree().CreateTween();
        tween.SetPauseMode(Tween.TweenPauseMode.Process); // Continue during pause
        tween.TweenProperty(this, "modulate:a", 0.0f, 0.3f).FromCurrent();
        
        // Use the existing transition screen if available
        if (Main.instance != null)
        {
            var transitionScreen = Main.instance.GetNode<TransitionScreen>("TransitionScreen");
            if (transitionScreen != null)
            {
                transitionScreen.Transition();
                await ToSignal(transitionScreen, TransitionScreen.SignalName.OnTransitionFinished);
            }
        }
        
        GetTree().Paused = false;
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
