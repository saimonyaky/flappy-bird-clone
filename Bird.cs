using Godot;
using System;

public partial class Bird : CharacterBody2D
{
	// Lực nhảy và trọng lực áp dụng lên chim
	[Export] public float JumpVelocity = -350.0f;
	[Export] public float Gravity = 1000.0f;
	[Export] public float MaxFallSpeed = 400.0f;

	public bool IsDead = false;
	
	private AudioStream _wingSound = GD.Load<AudioStream>("res://wing.ogg");
	private AudioStream _dieSound = GD.Load<AudioStream>("res://die.ogg");

	private AudioStreamPlayer2D _audioPlayer;

	public override void _Ready()
	{
		_audioPlayer = GetNode<AudioStreamPlayer2D>("PlayerAudio");
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		if (!IsDead)
		{
			// Áp dụng trọng lực
			velocity.Y += Gravity * (float)delta;
			if (velocity.Y > MaxFallSpeed) velocity.Y = MaxFallSpeed;

			// Xử lý hành động nhảy (Bấm Space hoặc Click chuột trái)
			if (Input.IsActionJustPressed("jump"))
			{
				velocity.Y = JumpVelocity;
				Rotation = Mathf.DegToRad(-30); // Ngóc đầu lên khi nhảy
				_audioPlayer.Stream = _wingSound;
				_audioPlayer.Play();
			}

			// Xoay đầu chú chim chúi xuống khi rơi tự do
			if (velocity.Y > 0)
			{
				Rotation = Mathf.LerpAngle(Rotation, Mathf.DegToRad(45), 5 * (float)delta);
			}
		}
		else
		{
			// Nếu chết, chim rơi thẳng đứng xuống đất
			velocity.Y += Gravity * (float)delta;
			Rotation = Mathf.LerpAngle(Rotation, Mathf.DegToRad(90), 10 * (float)delta);
		}

		Velocity = velocity;
		MoveAndSlide();
	}
	
	//public override void _Input(InputEvent @event)
	//{
		//if (@event.IsActionPressed("left")) TryMove(new Vector2I(-1, 0));
	//}

	public void Die()
	{
		if (IsDead) return;
		IsDead = true;
		_audioPlayer.Stream = _dieSound;
		_audioPlayer.Play();
		// Tắt va chạm để tránh kích hoạt lại các hiệu ứng chết nhiều lần
		GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred("disabled", true);
	}
}
