using Godot;
using System;

[GlobalClass]
public partial class NotificationManager : CanvasLayer
{
    private Label notificationLabel;
    private Timer fadeTimer;
    private static NotificationManager _instance;

    public static NotificationManager Instance => _instance;

    public override void _Ready()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else if (_instance != this)
        {
            GD.PrintErr("Multiple NotificationManager instances detected!");
            // Remove this duplicate instance
            QueueFree();
            return;
        }

        // Create the notification label
        notificationLabel = new Label();
        notificationLabel.HorizontalAlignment = HorizontalAlignment.Center;
        notificationLabel.VerticalAlignment = VerticalAlignment.Center;
        notificationLabel.AnchorTop = 0.8f;
        notificationLabel.AnchorBottom = 0.9f;
        notificationLabel.AnchorLeft = 0.2f;
        notificationLabel.AnchorRight = 0.8f;
        notificationLabel.Modulate = new Color(1, 1, 1, 0); // Start transparent
        AddChild(notificationLabel);

        // Create the fade timer
        fadeTimer = new Timer();
        fadeTimer.OneShot = true;
        fadeTimer.WaitTime = 2.0f; // Show notification for 2 seconds
        fadeTimer.Timeout += OnFadeTimerTimeout;
        AddChild(fadeTimer);
    }

    // Show a notification message
    public void ShowNotification(string message)
    {
        notificationLabel.Text = message;
        
        // Create a tween to fade in the notification
        var tween = CreateTween();
        tween.TweenProperty(notificationLabel, "modulate", new Color(1, 1, 1, 1), 0.5f);
        
        // Start the fade timer
        fadeTimer.Start();
    }

    private void OnFadeTimerTimeout()
    {
        // Create a tween to fade out the notification
        var tween = CreateTween();
        tween.TweenProperty(notificationLabel, "modulate", new Color(1, 1, 1, 0), 0.5f);
    }
}
