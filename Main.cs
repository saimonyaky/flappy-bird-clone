using Godot;
using System;

public partial class Main : Node2D
{
	[Export] public PackedScene PipeScene = GD.Load<PackedScene>("res://Pipe.tscn");
	
	private Timer _pipeSpawner;
	private Bird _bird;
	private PauseMenu _pauseMenu;
	private Label _scoreLabel;
	private TextureRect _gameOver;
	private AudioStreamPlayer2D _gameAudio;
	
	private int _score;
	private float _pipeMinY = 150f;
	private float _pipeMaxY = 350f;

	public override void _Ready()
	{
		_pipeSpawner = GetNode<Timer>("PipeSpawner");
		_bird = GetNode<Bird>("Bird");
		_pauseMenu = GetNode<PauseMenu>("PauseMenu");
		_scoreLabel = GetNode<Label>("UI/ScoreLabel");
		_gameOver = GetNode<TextureRect>("UI/GameOver");
		_gameAudio = GetNode<AudioStreamPlayer2D>("GameAudio");

		_pipeSpawner.Timeout += OnPipeSpawnerTimeout;
		_pauseMenu.RestartRequested += Restart;
		
		//NewGame();
	}
	
	//private void NewGame()
	//{
		//_bird.Spawn();
		//_score = 0;
		//_gameOver.Visible = false;
		//GetTree().Paused = false;
	//}

	private void OnPipeSpawnerTimeout()
	{
		if (_bird.IsDead) return;

		// Tiến hành tạo một bản sao của cặp ống
		Pipe pipeInstance = PipeScene.Instantiate<Pipe>();

		// Random độ cao ngẫu nhiên cho cặp ống để tạo độ uốn lượn cho màn chơi
		Random rng = new Random();
		float randomY = (float)rng.NextDouble() * (_pipeMaxY - _pipeMinY) + _pipeMinY;
		
		// Đặt vị trí xuất phát ở rìa phải màn hình (Ví dụ màn hình rộng 600px)
		pipeInstance.Position = new Vector2(650, randomY);

		// Kết nối các tín hiệu va chạm của Ống và Vùng tính điểm
		pipeInstance.GetNode<Area2D>("TopPipe").BodyEntered += OnBirdHitObstacle;
		pipeInstance.GetNode<Area2D>("BottomPipe").BodyEntered += OnBirdHitObstacle;
		pipeInstance.GetNode<Area2D>("ScoreArea").BodyEntered += OnBirdScored;

		AddChild(pipeInstance);
	}

	private void OnBirdHitObstacle(Node2D body)
	{
		if (body is Bird)
		{
			_bird.Die();
			_pipeSpawner.Stop();
			GD.Print("Game Over!");
			_gameOver.Visible = true;
			GetTree().Paused = true;
		}
	}

	private void OnBirdScored(Node2D body)
	{
		if (body is Bird && !_bird.IsDead)
		{
			if(_gameAudio != null)
			{
				_gameAudio.Play();
			}
			_score++;
			_scoreLabel.Text = $"Score: {_score}";
		}
	}
	
	private void Restart()
	{
		GetTree().ReloadCurrentScene();
		GD.Print("Restart!");
		//GetTree().Paused = false;
	}
}
