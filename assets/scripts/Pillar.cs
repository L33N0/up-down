using Godot;
using System;

public partial class Pillar : StaticBody2D
{
	[Export] public int speed = 200; 
	GameManager gm;
	Area2D area;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		area = GetNode<Area2D>("Area2D");
		gm = GetTree().Root.GetNode<GameManager>("Game/GameManager");
		area.BodyExited += OnBodyExited;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		Position -=  new Vector2(speed * (float)delta,0);
		
		if(Position.X < -1000)
		{
			area.BodyExited -= OnBodyExited;
			QueueFree();
		}
		
	}
	
	private void OnBodyExited(Node body)
	{
		if(!GameState.gameRestarted)
		gm.AddScore();
	}
	
}
