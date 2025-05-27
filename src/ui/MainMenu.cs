using Godot;

public partial class MainMenu : Control
{
    [Export]
    public PackedScene PlayScene;

    private Control _mainScreen;
    private Control _optionsScreen;
    private Control _mappingScreen;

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
    }

    private void OnPlayPressed()
    {
        // Load into an empty game board
        GetTree().ChangeSceneToFile(PlayScene.ResourcePath);
    }

    private void OnOptionsPressed()
    {
        // Slide to options
        var tween = GetTree().CreateTween().SetParallel(true);
        tween.TweenProperty(_mainScreen, "anchor_right", GetLocation(optionsIndex, mainIndex), Duration).FromCurrent();
        tween.TweenProperty(_optionsScreen, "anchor_right", GetLocation(optionsIndex, optionsIndex), Duration).FromCurrent();
        tween.TweenProperty(_mappingScreen, "anchor_right", GetLocation(optionsIndex, mappingIndex), Duration).FromCurrent();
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
    }

    private void OnMappingBackPressed()
    {
        var tween = GetTree().CreateTween().SetParallel(true);
        tween.TweenProperty(_mainScreen, "anchor_left", GetLocation(optionsIndex, mainIndex), Duration).FromCurrent();
        tween.TweenProperty(_optionsScreen, "anchor_left", GetLocation(optionsIndex, optionsIndex), Duration).FromCurrent();
        tween.TweenProperty(_mappingScreen, "anchor_left", GetLocation(optionsIndex, mappingIndex), Duration).FromCurrent();
    }

    private void OnChangeMappingPressed()
    {
        var tween = GetTree().CreateTween().SetParallel(true);
        tween.TweenProperty(_mainScreen, "anchor_right", GetLocation(mappingIndex, mainIndex), Duration).FromCurrent();
        tween.TweenProperty(_optionsScreen, "anchor_right", GetLocation(mappingIndex, optionsIndex), Duration).FromCurrent();
        tween.TweenProperty(_mappingScreen, "anchor_right", GetLocation(mappingIndex, mappingIndex), Duration).FromCurrent();
    }

    private float GetLocation(int targetIndex, int currentIndex) 
    {
        return 0.5f + currentIndex - targetIndex;
    }
}
