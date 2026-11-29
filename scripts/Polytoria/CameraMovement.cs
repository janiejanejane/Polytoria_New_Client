using Godot;
using System;

public partial class CameraMovement : Camera3D
{
	[Export] private Camera3D self = null;
	[Export] private MeshInstance3D PlayerHead = null;
	[Export] private float mouseSensitivity = .2f;
	
	private float zoom = 3f;
	private float prevZoom = 3f; // used for tweening
	
	private Vector3 Rotation;
	
	
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseMotion motion)
		{
			Rotation = new Vector3(-motion.ScreenRelative.Y * mouseSensitivity * 2, -motion.ScreenRelative.X * mouseSensitivity * 2, 0);
		}
		
			if (@event is InputEventMouseButton @mb)
			{
				if (@mb.ButtonIndex == MouseButton.WheelUp)
				{
					zoom -= 3f;
				}

			else if (@mb.ButtonIndex == MouseButton.WheelDown)
				{
					zoom += 3f;
				}
			}
			
			zoom = Mathf.Clamp(zoom, 0, 30f);

			
	}


	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		prevZoom += (zoom - prevZoom) / 3;

		
		
		int Up_Down = Input.IsKeyPressed(Key.Up) ? 1 : 0;
		int Down_Down = Input.IsKeyPressed(Key.Down) ? 1 : 0;
		int Left_Down = Input.IsKeyPressed(Key.Left) ? 1 : 0;
		int Right_Down = Input.IsKeyPressed(Key.Right) ? 1 : 0;	
		
		
		self.GlobalRotation += Input.IsMouseButtonPressed(MouseButton.Right) ?  Rotation *  (float) delta  : Vector3.Zero;
		self.GlobalRotation = self.GlobalRotation.Clamp(new Vector3(-1.3f, -3.15f, 0), new Vector3(1.3f, 3.15f, 0));
		
		GlobalPosition = PlayerHead.GlobalPosition + new Vector3(MathF.Sin(GlobalRotation.Y) * MathF.Cos(GlobalRotation.X), -MathF.Sin(GlobalRotation.X), MathF.Cos(GlobalRotation.Y) * MathF.Cos(GlobalRotation.X)) * prevZoom + new Vector3(0, 10.8f, 0);
		
		Rotation = Vector3.Zero;
		// Position
		
	}
}
