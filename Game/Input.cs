using Godot;

namespace Space.Game;

public partial class Input : Node
{
    public static Input Instance { get; private set; }

    public class State
    {
        public bool Left;
        public bool Right;
        public bool Up;
        public bool Down;
        public bool Shift;
        public bool Ctrl;
        public bool Stage;
        public bool ZoomIn;
        public bool ZoomOut;
        public bool SpeedUpTime;
        public bool SlowDownTime;
        public bool RotateClockwise;
        public bool RotateCounterClockwise;
        public bool PanCamera;
        public Vector2 MousePosition;
        public Vector2 MouseDelta;
    }

    public State CurrentState { get; private set; }

    public override void _Ready()
    {
        Instance = this;
        CurrentState = new();
    }

    public override void _Process(double delta)
    {
        Vector2 mousePrevious = CurrentState.MousePosition;
        CurrentState = new();
        
        CurrentState.Left = Godot.Input.IsActionPressed("Left");
        CurrentState.Right = Godot.Input.IsActionPressed("Right");
        CurrentState.Up = Godot.Input.IsActionPressed("Up");
        CurrentState.Down = Godot.Input.IsActionPressed("Down");
        CurrentState.Shift = Godot.Input.IsActionPressed("Shift");
        CurrentState.Ctrl = Godot.Input.IsActionPressed("Ctrl");
        CurrentState.Stage = Godot.Input.IsActionPressed("Stage");
        CurrentState.ZoomIn = Godot.Input.IsActionJustPressed("ZoomIn");
        CurrentState.ZoomOut = Godot.Input.IsActionJustPressed("ZoomOut");
        CurrentState.SpeedUpTime = Godot.Input.IsActionJustPressed("SpeedUpTime");
        CurrentState.SlowDownTime = Godot.Input.IsActionJustPressed("SlowDownTime");
        CurrentState.RotateClockwise = Godot.Input.IsActionPressed("RotateClockwise");
        CurrentState.RotateCounterClockwise = Godot.Input.IsActionPressed("RotateCounterclockwise");
        CurrentState.PanCamera = Godot.Input.IsActionPressed("PanCamera");
        
        CurrentState.MousePosition = GetViewport().GetMousePosition();
        CurrentState.MouseDelta = CurrentState.MousePosition - mousePrevious;
    }

    //public override void _Input(InputEvent @event)
    //{
    //    if (@event is InputEventMouseButton mouseButtonEvent)
    //    {
    //        if (mouseButtonEvent.IsPressed())
    //        {
    //            
    //        }
    //    }
    //}
}