using Godot;

public class WindowsManager : Node
{
    public override void _Ready()
    {
        OS.MinWindowSize = new Vector2(860, 400);
    }
}