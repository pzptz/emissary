using Godot;
using System.Threading.Tasks;

public partial class GameManager : Node
{
    private static GameManager _instance;
    public static GameManager Instance => _instance;
    
    private Main mainInstance;
    private PackedScene mainMenuScene;
    private Control mainMenuInstance;
    
    public override void _Ready()
    {
        if (_instance != null)
        {
            QueueFree();
            return;
        }
        
        _instance = this;
        ProcessMode = ProcessModeEnum.Always;
        
        mainMenuScene = GD.Load<PackedScene>("res://src/ui/main_menu.tscn");
        CreateMainMenu();
    }

    private void CreateMainMenu()
    {
        if (mainMenuInstance == null && mainMenuScene != null)
        {
            mainMenuInstance = mainMenuScene.Instantiate<Control>();
            mainMenuInstance.AddToGroup("main_menu");
            AddChild(mainMenuInstance);
            mainMenuInstance.Visible = true;
            // Make sure MainMenu is shown on top
            MoveChild(mainMenuInstance, GetChildCount() - 1);
        }
    }
    
    public void SetMainInstance(Main main)
    {
        mainInstance = main;
    }
    
    public Main GetMainInstance()
    {
        return mainInstance;
    }
    
    public async Task LoadLevel(PackedScene levelScene, string spawnPointName = "")
    {
        // If we have a menu showing, hide it
        if (mainMenuInstance != null)
        {
            mainMenuInstance.Visible = false;
            mainMenuInstance.ProcessMode = Node.ProcessModeEnum.Disabled;
        }
        
        // If Main doesn't exist, create it
        if (mainInstance == null)
        {
            var mainScene = GD.Load<PackedScene>("res://src/engine/main.tscn");
            mainInstance = mainScene.Instantiate<Main>();
            GetTree().Root.AddChild(mainInstance);
        } else {
            GetTree().Paused = false;
            mainInstance.SetPaused(false);
        }
        
        mainInstance.Visible = true;
        mainInstance.ProcessMode = Node.ProcessModeEnum.Always;
        var gameplay = mainInstance.GetNodeOrNull<Node2D>("Gameplay");
        if (gameplay != null)
        {
            gameplay.Visible = true;
        }
        
        // Reset transition screen's ColorRect
        var transitionScreen = mainInstance.GetNodeOrNull<TransitionScreen>("TransitionScreen");
        if (transitionScreen != null)
        {
            var colorRect = transitionScreen.GetNodeOrNull<ColorRect>("MyColorRect");
            if (colorRect != null)
            {
                colorRect.Visible = false;
                colorRect.Modulate = new Color(1, 1, 1, 1);
            }
        }
        
        // Set the spawn point if provided
        if (!string.IsNullOrEmpty(spawnPointName))
        {
            LevelTransition.nextSpawnpointName = spawnPointName;
        }
        
        await mainInstance.SetLevel(levelScene);
    }

    public void ShowMainMenu()
    {
        // Hide the game if it exists
        if (mainInstance != null)
        {
            // Reset transition screen before hiding Main
            var transitionScreen = mainInstance.GetNodeOrNull<TransitionScreen>("TransitionScreen");
            if (transitionScreen != null)
            {
                // Get the ColorRect and hide it
                var colorRect = transitionScreen.GetNodeOrNull<ColorRect>("MyColorRect");
                if (colorRect != null)
                {
                    colorRect.Visible = false;
                    colorRect.Modulate = new Color(1, 1, 1, 0);
                }
                
                // Stop any running animations
                var animPlayer = transitionScreen.GetNodeOrNull<AnimationPlayer>("MyAnimationPlayer");
                if (animPlayer != null && animPlayer.IsPlaying())
                {
                    animPlayer.Stop();
                }
            }
            
            mainInstance.Visible = false;
            mainInstance.ProcessMode = Node.ProcessModeEnum.Disabled;
            
            // Clear the current level to free memory and ensure no background shows
            var gameplay = mainInstance.GetNodeOrNull<Node2D>("Gameplay");
            if (gameplay != null)
            {
                foreach (Node child in gameplay.GetChildren())
                {
                    child.QueueFree();
                }
                gameplay.Visible = false;
            }
            
            mainInstance.ClearCurrentLevel();
        }
        
        // Show MainMenu if it exists, or create it
        if (mainMenuInstance != null)
        {
            mainMenuInstance.Visible = true;
            mainMenuInstance.ProcessMode = Node.ProcessModeEnum.Always;
            // Ensure MainMenu is on top
            MoveChild(mainMenuInstance, GetChildCount() - 1);
        }
        else
        {
            CreateMainMenu();
        }
    }
    
    public void HideMainMenu()
    {
        if (mainMenuInstance != null)
        {
            mainMenuInstance.Visible = false;
            mainMenuInstance.ProcessMode = Node.ProcessModeEnum.Disabled;
        }
        
        if (mainInstance != null)
        {
            mainInstance.Visible = true;
            mainInstance.ProcessMode = Node.ProcessModeEnum.Always;
        }
    }
}
