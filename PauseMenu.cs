using Godot;
using System;

public partial class PauseMenu : Control
{
	[Signal]
	public delegate void RestartRequestedEventHandler();
	
	private Control _pauseMenu;
	
	public override void _Ready()
	{
		var pauseBtn = GetNode<Button>("%PauseBtn");
		_pauseMenu = GetNode<Control>("%PauseMenu");
		var resumeBtn = GetNode<Button>("%Resume");
		var restartBtn = GetNode<Button>("%Restart");
		var quitBtn = GetNode<Button>("%Quit");
		
		pauseBtn.Pressed += () => {Pause();};
		_pauseMenu.Visible = false;
		_pauseMenu.ProcessMode = ProcessModeEnum.Always;
		resumeBtn.Pressed += Resume;
		restartBtn.Pressed += Restart;
		quitBtn.Pressed += Quit;
	}
	
	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("escape"))
		//if (@event is InputEventKey keyEvent && keyEvent.Pressed && keyEvent.Keycode == Key.Escape)
		{
			//GD.Print("escape!");
			Pause();
		}
		
	}
	
	private void Resume()
	{
		GetTree().Paused = false;
		_pauseMenu.Visible = false;
	}
	
	private void Pause()
	{
		GD.Print("pause!");
		this.Visible = true;
		GetTree().Paused = true;
	}
	
	private void Restart()
	{
		GetTree().Paused = false;
		_pauseMenu.Visible = false;
		// Phát tín hiệu ra ngoài để Node cha (Main) nghe thấy
		EmitSignal(SignalName.RestartRequested);
	}
	
	private void Quit()
	{
		GD.Print("Chuyển Scene!");
		//GetTree().ChangeSceneToFile("res://node_2d.tscn");
	}
}
