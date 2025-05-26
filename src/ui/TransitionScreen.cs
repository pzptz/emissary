using Godot;
using System;

public partial class TransitionScreen : CanvasLayer
{
  ColorRect colorRect;
  AnimationPlayer animationPlayer;

  [Signal]
  public delegate void OnTransitionFinishedEventHandler();

  public override void _Ready()
  {
    base._Ready();
    colorRect = GetNode<ColorRect>("MyColorRect");
    animationPlayer = GetNode<AnimationPlayer>("MyAnimationPlayer");
    colorRect.Visible = false;
    animationPlayer.AnimationFinished += _OnAnimationFinished;
  }

  public void Transition()
  {
    colorRect.Visible = true;
    animationPlayer.Play("fade_to_black");
  }

  private void _OnAnimationFinished(StringName anim_name)
  {
    GD.Print("Animation finished", anim_name);
    if (anim_name == "fade_to_black")
    {
      EmitSignal(SignalName.OnTransitionFinished);
      animationPlayer.Play("fade_to_transparent");
    }
    else if (anim_name == "fade_to_transparent")
    {
      colorRect.Visible = false;
    }
  }
}
