using Godot;
using System;

public partial class Player : CharacterBody2D
{
	public int gravity = 20000;
	public bool isDead = false;
	CollisionShape2D clShape;
	
	public override void _Ready()
	{
		
		clShape = GetNode<CollisionShape2D>("CollisionShape2D");
	}
	
	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;
		
		velocity.Y = gravity * (float)delta;

		Velocity = velocity;
		MoveAndSlide();
		
		if (GetSlideCollisionCount()>0)
		{
			clShape.Disabled = true;
			isDead = true;
			gravity = 40000;
			GameState.playDeathSound();
		}
		
	}
	
	public void gravSwap()
	{
		gravity *= -1;
	}
}
