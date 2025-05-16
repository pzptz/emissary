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

  public override void _Ready() {
    _CreateActionList();
  }

  public void _CreateActionList() {
    InputMap.LoadFromProjectSettings();
    foreach (Node item in actionList.GetChildren()) {
      item.QueueFree();
    }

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
    }

    Inputs.SetButtons();
  }

  public void _OnInputButtonPressed(Button button, string action) {
    if (!isRemapping) {
      isRemapping = true;
      actionToRemap = action;
      remappingButton = button;
      (button.FindChild("LabelInput") as Label).Text = "Press Key to bind...";
    }
  }

  public override void _Input(InputEvent inputEvent) {
    if (isRemapping) {
      if (inputEvent is InputEventKey || (inputEvent is InputEventMouseButton && inputEvent.IsPressed())) {
        // Turn double click into single click
        if (inputEvent is InputEventMouseButton && (inputEvent as InputEventMouseButton).DoubleClick) {
          (inputEvent as InputEventMouseButton).DoubleClick = false;
        }

        InputMap.ActionEraseEvents(actionToRemap);
        InputMap.ActionAddEvent(actionToRemap, inputEvent);
        _UpdateActionList(remappingButton, inputEvent);

        isRemapping = false;
        actionToRemap = null;
        remappingButton = null;

        AcceptEvent();
        
        Inputs.SetButtons();
      }
    }
  }

  public void _UpdateActionList(Button button, InputEvent inputEvent) {
    (button.FindChild("LabelInput") as Label).Text = inputEvent.AsText().TrimSuffix(" (Physical)");
  }

  public void _OnResetButtonPressed() {
    _CreateActionList();
  }
}
