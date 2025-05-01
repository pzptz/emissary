using Godot;

public partial class MainMenu : Control
{
    [Export]
    public PackedScene PlayScene;

    private Control _optionsScreen;
    private Control _mainScreen;

    // Animation Settings
    private const float Duration = 0.2f;
    private const float Left = -0.5f;
    private const float Middle = 0.5f;
    private const float Right = 1.5f;

    public override void _Ready()
    {
        _optionsScreen = GetNode<Control>("./OptionsScreen");
        _mainScreen = GetNode<Control>("MainScreen");
    }

    private void OnPlayPressed()
    {
        // Load into an empty game board
        GetTree().ChangeSceneToFile(PlayScene.ResourcePath);
    }

    private void OnOptionsPressed()
    {
        // Slide to options
        var tween = GetTree().CreateTween();
        tween.TweenProperty(_mainScreen, "anchor_right", Left, Duration).FromCurrent();
        tween.TweenProperty(_optionsScreen, "anchor_right", Middle, Duration).FromCurrent();
    }

    private void OnQuitPressed()
    {
        GetTree().Quit();
    }

    private void OnBackPressed()
    {
        var tween = GetTree().CreateTween();
        tween.TweenProperty(_optionsScreen, "anchor_left", Right, Duration).FromCurrent();
        tween.TweenProperty(_mainScreen, "anchor_left", Middle, Duration).FromCurrent();
    }
}