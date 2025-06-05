using Godot;
using System.Threading.Tasks;

public partial class GameManager : Node
{
    private static GameManager _instance;
    public static GameManager Instance => _instance;
    
    private Main mainInstance;
    private PackedScene mainMenuScene;
    private Control currentMenu;
    private CanvasLayer menuLayer;
    
    public override void _Ready()
    {
        if (_instance != null)
        {
            QueueFree();
            return;
        }
        
        _instance = this;
        ProcessMode = ProcessModeEnum.Always;
        
        // Create a CanvasLayer for menus to ensure they're always on top
        menuLayer = new CanvasLayer();
        menuLayer.Name = "MenuLayer";
        menuLayer.Layer = 10; // High layer to ensure it's on top
        AddChild(menuLayer);
        
        mainMenuScene = GD.Load<PackedScene>("res://src/ui/main_menu.tscn");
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
        if (currentMenu != null)
        {
            currentMenu.QueueFree();
            currentMenu = null;
        }
        
        // If Main doesn't exist, create it
        if (mainInstance == null)
        {
            var mainScene = GD.Load<PackedScene>("res://src/engine/main.tscn");
            mainInstance = mainScene.Instantiate<Main>();
            GetTree().Root.AddChild(mainInstance);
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
        
        // Load the level
        await mainInstance.SetLevel(levelScene);
    }

    public void ShowMainMenu()
    {
        // First, remove ALL existing MainMenu instances in the scene
        var existingMenus = GetTree().GetNodesInGroup("main_menu");
        foreach (var menu in existingMenus)
        {
            GD.Print($"Found existing menu: {menu.Name}, removing it");
            menu.QueueFree();
        }
        
        // Remove our tracked menu reference
        if (currentMenu != null)
        {
            currentMenu.QueueFree();
            currentMenu = null;
        }
        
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
            
            // Hide the entire Main node
            mainInstance.Visible = false;
            mainInstance.ProcessMode = Node.ProcessModeEnum.Disabled;
            
            // Clear the current level to free memory and ensure no background shows
            var gameplay = mainInstance.GetNodeOrNull<Node2D>("Gameplay");
            if (gameplay != null)
            {
                // Remove all children from Gameplay (this removes the current level)
                foreach (Node child in gameplay.GetChildren())
                {
                    child.QueueFree();
                }
                gameplay.Visible = false;
            }
            
            // Clear the currentLevel reference in Main to prevent disposal errors
            mainInstance.ClearCurrentLevel();
            
            // Clear the currentLevel reference in Main to prevent disposal errors
            mainInstance.Call("_clear_current_level");
        }
        
        // Create and show new main menu
        if (mainMenuScene == null)
        {
            GD.PrintErr("MainMenu scene is null!");
            return;
        }
        
        currentMenu = mainMenuScene.Instantiate<Control>();
        currentMenu.AddToGroup("main_menu"); // Add to group for tracking
        menuLayer.AddChild(currentMenu);
        currentMenu.Visible = true;
        
        GD.Print($"Menu created and added. Visible: {currentMenu.Visible}, Parent: {currentMenu.GetParent().Name}");
    }
    
    public void HideMainMenu()
    {
        if (currentMenu != null)
        {
            currentMenu.QueueFree();
            currentMenu = null;
        }
        
        // Show the game again
        if (mainInstance != null)
        {
            mainInstance.Visible = true;
            mainInstance.ProcessMode = Node.ProcessModeEnum.Always;
        }
    }
}
