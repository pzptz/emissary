using Godot;
using System;
using System.Collections.Generic;

public partial class MappingScreen : Control
{
  [Export] public PackedScene inputButtonScene;
  [Export] public BoxContainer actionList;
  
  public bool isRemapping = false;
  public string actionToRemap = null;
  public Button remappingButton = null;
  
  private static readonly string configFilename = "user://config.cfg";
  private ConfigFile config = new();

  public static Dictionary<string, string> inputActions = new Dictionary<string, string> {
    {"move_left", "Move left"},
    {"move_right", "Move right"},
    {"move_up", "Move up"},
    {"move_down", "Move down"},
    {"jump", "Jump"},
    {"roll", "Roll"},
    {"grapple", "Grapple"},
    {"interact", "Interact"}
  };

  private Node _dialogic;

  public override void _Ready() {
    _dialogic = GetNode("/root/Dialogic");
    _CreateActionList(false);
  }
  
  private void UpdateDialogicVariables() {
    GodotObject dialogicVariables = (GodotObject)_dialogic.Get("VAR");
    
    // loop through all input actions and set them in dialogic variables
    foreach (var action in inputActions.Keys) {
      var events = InputMap.ActionGetEvents(action);
      dialogicVariables.Set(action, events[0].AsText().TrimSuffix(" (Physical)"));
    }
  }
  
  public void _CreateActionList(bool reset) {
    // Reset input map
    InputMap.LoadFromProjectSettings();
    if (!reset) {
      // Load saved controls from file into input map
      Error err = config.Load(configFilename);
      if (err == Error.Ok) {
        foreach (string action in config.GetSectionKeys("controls")) {
          InputMap.ActionEraseEvents(action);
          InputMap.ActionAddEvent(action, (InputEvent)config.GetValue("controls", action));
        }
      } else {
        GD.Print("Error loading controls from config file: " + err.ToString());
      }
    }

    // Clear all keybind buttons from UI
    foreach (Node item in actionList.GetChildren()) {
      item.QueueFree();
    }

    // Create UI elements for each new keybind
    foreach (string action in inputActions.Keys) {
      var button = inputButtonScene.Instantiate() as Button;
      var actionLabel = button.FindChild("LabelAction") as Label;
      var inputLabel = button.FindChild("LabelInput") as Label;

      actionLabel.Text = inputActions[action];

      var events = InputMap.ActionGetEvents(action);
      // if (events.Length > 0) {
        inputLabel.Text = events[0].AsText().TrimSuffix(" (Physical)");
      // } else {
      //   inputLabel.Text = "";
      // }

      actionList.AddChild(button);
      button.Pressed += () => _OnInputButtonPressed(button, action);
    
      // Update save file
      config.SetValue("controls", action, events[0]);
    }

    // Update Paul's input infrastructure with the new input map
    Inputs.SetButtons();
    
    UpdateDialogicVariables();
    
    // Save the config file
    config.Save(configFilename);
  }

  public void _OnInputButtonPressed(Button button, string action) {
    if (!isRemapping) {
      isRemapping = true;
      actionToRemap = action;
      remappingButton = button;
      (button.FindChild("LabelInput") as Label).Text = "Press Key to bind...";
    }
    AudioManager.PlaySfx("click.wav");
  }

  public override void _Input(InputEvent inputEvent) {
    if (isRemapping) {
      if (inputEvent is InputEventKey || (inputEvent is InputEventMouseButton && inputEvent.IsPressed())) {
        // Turn double click into single click
        if (inputEvent is InputEventMouseButton && (inputEvent as InputEventMouseButton).DoubleClick) {
          (inputEvent as InputEventMouseButton).DoubleClick = false;
        }

        // Do remapping on input map
        InputMap.ActionEraseEvents(actionToRemap);
        InputMap.ActionAddEvent(actionToRemap, inputEvent);
        
        // Save to file
        config.SetValue("controls", actionToRemap, inputEvent);
        config.Save(configFilename);

        // Update UI
        _UpdateActionList(remappingButton, inputEvent);

        isRemapping = false;
        actionToRemap = null;
        remappingButton = null;

        AcceptEvent();

        // Update Paul infrastructure
        Inputs.SetButtons();
        
        UpdateDialogicVariables();
      }
    }
  }

  public void _UpdateActionList(Button button, InputEvent inputEvent) {
    (button.FindChild("LabelInput") as Label).Text = inputEvent.AsText().TrimSuffix(" (Physical)");
  }

  public void _OnResetButtonPressed() {
    _CreateActionList(true);
    AudioManager.PlaySfx("click.wav");
  }
}
