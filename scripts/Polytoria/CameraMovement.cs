using Godot;
using System;

public partial class CameraMovement : Camera3D
{
	[Export] private Camera3D self = null;
	[Export] private float mouseSensitivity = .2f;
	private Vector3 Rotation;
	
	
	public override void _Input(InputEvent eventt)
	{
		if (eventt is InputEventMouseMotion motion)
		{
			Rotation = new Vector3(-motion.ScreenRelative.Y * mouseSensitivity, -motion.ScreenRelative.X * mouseSensitivity, 0);
		}
	}
	
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
		float rotY = self.GlobalRotation.Y;
		int speed = 15;
		int D_Down = Input.IsKeyPressed(Key.D) ? 1 : 0;
		int A_Down = Input.IsKeyPressed(Key.A) ? 1 : 0;
		int W_Down = Input.IsKeyPressed(Key.W) ? 1 : 0;
		int S_Down = Input.IsKeyPressed(Key.S) ? 1 : 0;
		int E_Down = Input.IsKeyPressed(Key.E) ? 1 : 0;
		int Q_Down = Input.IsKeyPressed(Key.Q) ? 1 : 0;	
		
		
		int Up_Down = Input.IsKeyPressed(Key.Up) ? 1 : 0;
		int Down_Down = Input.IsKeyPressed(Key.Down) ? 1 : 0;
		int Left_Down = Input.IsKeyPressed(Key.Left) ? 1 : 0;
		int Right_Down = Input.IsKeyPressed(Key.Right) ? 1 : 0;	
		
		Vector3 Movement = new Vector3(D_Down - A_Down, E_Down - Q_Down, S_Down - W_Down).Normalized();
		self.GlobalRotation += Input.IsMouseButtonPressed(MouseButton.Right) ?  Rotation *  (float) delta  : Vector3.Zero;
		self.GlobalRotation = self.GlobalRotation.Clamp(new Vector3(-1.3f, -3.15f, 0), new Vector3(1.3f, 3.15f, 0));
		self.GlobalPosition += Movement.Rotated(Vector3.Up, rotY) * (float) delta * speed;
		Rotation = Vector3.Zero;
		// Position
		
	}
}
