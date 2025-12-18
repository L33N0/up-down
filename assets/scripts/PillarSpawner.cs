using Godot;
using System;

public partial class PillarSpawner : Node2D
{
	float timer = 0;
	float spawnRate = 3;
	[Export] public PackedScene pillar;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		spawnPillar();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		timer += (float)delta;
		
		
		if(timer >= spawnRate)
		{
			spawnPillar();
			timer = 0;
		}
		
	}
	
	void spawnPillar()
	{
		int yOffset = GD.RandRange(1150,1485);
		Node2D pillarInstance = (Node2D)pillar.Instantiate();
		pillarInstance.Position = new Vector2(Position.X,Position.Y-yOffset);
		
		ColorRect colorRect1 = pillarInstance.GetNode<ColorRect>("ColorRect");
		ColorRect colorRect2 = pillarInstance.GetNode<ColorRect>("ColorRect2");
		
		Color[] colors = new Color[]
		{
			Colors.Red,
			Colors.Green,
			Colors.Blue,
			Colors.Yellow,
			Colors.Magenta
		};

		int rndNum =  GD.RandRange(0,colors.Length-1);
		Color chosenColor = colors[rndNum];
		
		colorRect1.Color = chosenColor;
		colorRect2.Color = chosenColor;
		
		AddChild(pillarInstance);
		
	}
}
