using Godot;
using System;

public partial class Pipe : Node2D
{
	[Export] public float Speed = 200.0f;

	public override void _Process(double delta)
	{
		// Di chuyển ống sang bên trái
		Position += new Vector2(-Speed * (float)delta, 0);

		// Nếu ống vượt quá góc trái màn hình (ví dụ tọa độ X < -100), tự hủy để tránh tràn RAM
		if (Position.X < -100)
		{
			QueueFree();
		}
	}
}
