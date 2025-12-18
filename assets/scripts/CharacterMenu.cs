using Godot;
using System;

public partial class CharacterMenu : MarginContainer
{
	Button squareButton1;
	Button squareButton2;
	Button squareButton3;
	Button squareButton4;
	Button squareButton5;
	Button squareButton6;
	Button triangleButton1;
	Button triangleButton2;
	Button triangleButton3;
	Button triangleButton4;
	Button triangleButton5;
	Button triangleButton6;
	Button circleButton1;
	Button circleButton2;
	Button circleButton3;
	Button circleButton4;
	Button circleButton5;
	Button circleButton6;
	GameManager gm;
	Control lockNode1;
	Control lockNode2;
	Control lockNode3;
	Control lockNode4;
	Control lockNode5;
	Control lockNode6;
	Control lockNode7;
	Control lockNode8;
	Control lockNode9;
	Control lockNode10;
	Control lockNode11;
	Control lockNode12;
	Control lockNode13;
	Control lockNode14;
	Control lockNode15;
	Control lockNode16;
	Control lockNode17;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
		gm = GetParent<GameManager>();
		squareButton1 = GetNode<Button>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/SquareRow1/Square 1");
		squareButton2 = GetNode<Button>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/SquareRow1/Square 2");
		squareButton3 = GetNode<Button>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/SquareRow1/Square 3");
		squareButton4 = GetNode<Button>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/SquareRow2/Square 4");
		squareButton5 = GetNode<Button>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/SquareRow2/Square 5");
		squareButton6 = GetNode<Button>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/SquareRow2/Square 6");
		triangleButton1 = GetNode<Button>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/TriangleRow1/Triangle 1");
		triangleButton2 = GetNode<Button>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/TriangleRow1/Triangle 2");
		triangleButton3 = GetNode<Button>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/TriangleRow1/Triangle 3");
		triangleButton4 = GetNode<Button>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/TriangleRow2/Triangle 4");
		triangleButton5 = GetNode<Button>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/TriangleRow2/Triangle 5");
		triangleButton6 = GetNode<Button>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/TriangleRow2/Triangle 6");
		circleButton1 = GetNode<Button>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/CircleRow1/Circle 1");
		circleButton2 = GetNode<Button>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/CircleRow1/Circle 2");
		circleButton3 = GetNode<Button>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/CircleRow1/Circle 3");
		circleButton4 = GetNode<Button>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/CircleRow2/Circle 4");
		circleButton5 = GetNode<Button>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/CircleRow2/Circle 5");
		circleButton6 = GetNode<Button>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/CircleRow2/Circle 6");
		
		lockNode1 = GetNode<Control>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/SquareRow1/Square 2/LockNode1");
		lockNode2 = GetNode<Control>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/SquareRow1/Square 3/LockNode2");
		lockNode3 = GetNode<Control>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/SquareRow2/Square 4/LockNode3");
		lockNode4 = GetNode<Control>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/SquareRow2/Square 5/LockNode4");
		lockNode5 = GetNode<Control>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/SquareRow2/Square 6/LockNode5");
		lockNode6 = GetNode<Control>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/CircleRow1/Circle 1/LockNode6");
		lockNode7 = GetNode<Control>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/CircleRow1/Circle 2/LockNode7");
		lockNode8 = GetNode<Control>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/CircleRow1/Circle 3/LockNode8");
		lockNode9 = GetNode<Control>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/CircleRow2/Circle 4/LockNode9");
		lockNode10 = GetNode<Control>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/CircleRow2/Circle 5/LockNode10");
		lockNode11 = GetNode<Control>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/CircleRow2/Circle 6/LockNode11");
		lockNode12 = GetNode<Control>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/TriangleRow1/Triangle 1/LockNode12");
		lockNode13 = GetNode<Control>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/TriangleRow1/Triangle 2/LockNode13");
		lockNode14 = GetNode<Control>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/TriangleRow1/Triangle 3/LockNode14");
		lockNode15 = GetNode<Control>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/TriangleRow2/Triangle 4/LockNode15");
		lockNode16 = GetNode<Control>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/TriangleRow2/Triangle 5/LockNode16");
		lockNode17 = GetNode<Control>("CharacterSelectBackground/DeathMenuContainer/VBoxContainer/TriangleRow2/Triangle 6/LockNode17");
		
		
		squareButton1.Pressed += square1ButtonPressed;
		squareButton2.Pressed += square2ButtonPressed;
		squareButton3.Pressed += square3ButtonPressed;
		squareButton4.Pressed += square4ButtonPressed;
		squareButton5.Pressed += square5ButtonPressed;
		squareButton6.Pressed += square6ButtonPressed;
		triangleButton1.Pressed += triangle1ButtonPressed;
		triangleButton2.Pressed += triangle2ButtonPressed;
		triangleButton3.Pressed += triangle3ButtonPressed;
		triangleButton4.Pressed += triangle4ButtonPressed;
		triangleButton5.Pressed += triangle5ButtonPressed;
		triangleButton6.Pressed += triangle6ButtonPressed;
		circleButton1.Pressed += circle1ButtonPressed;
		circleButton2.Pressed += circle2ButtonPressed;
		circleButton3.Pressed += circle3ButtonPressed;
		circleButton4.Pressed += circle4ButtonPressed;
		circleButton5.Pressed += circle5ButtonPressed;
		circleButton6.Pressed += circle6ButtonPressed;
		
		squareButton2.Disabled = true;
		squareButton3.Disabled = true;
		squareButton4.Disabled = true;
		squareButton5.Disabled = true;
		squareButton6.Disabled = true;
		triangleButton1.Disabled = true;
		triangleButton2.Disabled = true;
		triangleButton3.Disabled = true;
		triangleButton4.Disabled = true;
		triangleButton5.Disabled = true;
		triangleButton6.Disabled = true;
		circleButton1.Disabled = true;
		circleButton2.Disabled = true;
		circleButton3.Disabled = true;
		circleButton4.Disabled = true;
		circleButton5.Disabled = true;
		circleButton6.Disabled = true;
		
		
		
	}
	
	private void square1ButtonPressed()
	{
		GameState.chosenTexture = squareButton1.Icon;
		GetTree().ReloadCurrentScene();
		GameState.playSelectSound();
	}
	
	private void square2ButtonPressed()
	{
		GameState.chosenTexture = squareButton2.Icon;
		GetTree().ReloadCurrentScene();
		GameState.playSelectSound();
	}
	
	private void square3ButtonPressed()
	{
		GameState.chosenTexture = squareButton3.Icon;
		GetTree().ReloadCurrentScene();
		GameState.playSelectSound();
	}
	
	private void square4ButtonPressed()
	{
		GameState.chosenTexture = squareButton4.Icon;
		GetTree().ReloadCurrentScene();
		GameState.playSelectSound();
	}
	
	private void square5ButtonPressed()
	{
		GameState.chosenTexture = squareButton5.Icon;
		GetTree().ReloadCurrentScene();
		GameState.playSelectSound();
	}
	
	private void square6ButtonPressed()
	{
		GameState.chosenTexture = squareButton6.Icon;
		GetTree().ReloadCurrentScene();
		GameState.playSelectSound();
	}
	
	private void triangle1ButtonPressed()
	{
		GameState.chosenTexture = triangleButton1.Icon;
		GetTree().ReloadCurrentScene();
		GameState.playSelectSound();
	}
	
	private void triangle2ButtonPressed()
	{
		GameState.chosenTexture = triangleButton2.Icon;
		GetTree().ReloadCurrentScene();
		GameState.playSelectSound();
	}
	
	private void triangle3ButtonPressed()
	{
		GameState.chosenTexture = triangleButton3.Icon;
		GetTree().ReloadCurrentScene();
		GameState.playSelectSound();
	}
	
	private void triangle4ButtonPressed()
	{
		GameState.chosenTexture = triangleButton4.Icon;
		GetTree().ReloadCurrentScene();
		GameState.playSelectSound();
	}
	
	private void triangle5ButtonPressed()
	{
		GameState.chosenTexture = triangleButton5.Icon;
		GetTree().ReloadCurrentScene();
		GameState.playSelectSound();
	}
	
	private void triangle6ButtonPressed()
	{
		GameState.chosenTexture = triangleButton6.Icon;
		GetTree().ReloadCurrentScene();
		GameState.playSelectSound();
	}
	
	private void circle1ButtonPressed()
	{
		GameState.chosenTexture = circleButton1.Icon;
		GetTree().ReloadCurrentScene();
		GameState.playSelectSound();
	}
	
	private void circle2ButtonPressed()
	{
		GameState.chosenTexture = circleButton2.Icon;
		GetTree().ReloadCurrentScene();
		GameState.playSelectSound();
	}
	
	private void circle3ButtonPressed()
	{
		GameState.chosenTexture = circleButton3.Icon;
		GetTree().ReloadCurrentScene();
		GameState.playSelectSound();
	}
	
	private void circle4ButtonPressed()
	{
		GameState.chosenTexture = circleButton4.Icon;
		GetTree().ReloadCurrentScene();
		GameState.playSelectSound();
	}
	
	private void circle5ButtonPressed()
	{
		GameState.chosenTexture = circleButton5.Icon;
		GetTree().ReloadCurrentScene();
		GameState.playSelectSound();
	}
	
	private void circle6ButtonPressed()
	{
		GameState.chosenTexture = circleButton6.Icon;
		GetTree().ReloadCurrentScene();
		GameState.playSelectSound();
	}
	
	public void CheckUnlocks()
	{
		if(gm.highScore >= 10)
		{
			squareButton2.Disabled = false;
			lockNode1.Visible = false;
		}
		
		if(gm.highScore >= 20)
		{
			squareButton3.Disabled = false;
			lockNode2.Visible = false;
		}
		
		if(gm.highScore >= 30)
		{
			squareButton4.Disabled = false;
			lockNode3.Visible = false;
		}
		
		if(gm.highScore >= 40)
		{
			squareButton5.Disabled = false;
			lockNode4.Visible = false;
		}
		
		if(gm.highScore >= 50)
		{
			squareButton6.Disabled = false;
			lockNode5.Visible = false;
		}
		
		if(gm.highScore >= 100)
		{
			circleButton1.Disabled = false;
			lockNode6.Visible = false;
		}
		
		if(gm.highScore >= 150)
		{
			circleButton2.Disabled = false;
			lockNode7.Visible = false;
		}
		
		if(gm.highScore >= 200)
		{
			circleButton3.Disabled = false;
			lockNode8.Visible = false;
		}
		
		if(gm.highScore >= 250)
		{
			circleButton4.Disabled = false;
			lockNode9.Visible = false;
		}
		
		if(gm.highScore >= 300)
		{
			circleButton5.Disabled = false;
			lockNode10.Visible = false;
		}
		
		if(gm.highScore >= 350)
		{
			circleButton6.Disabled = false;
			lockNode11.Visible = false;
		}
		
		if(gm.highScore >= 400)
		{
			triangleButton1.Disabled = false;
			lockNode12.Visible = false;
		}
		
		if(gm.highScore >= 500)
		{
			triangleButton2.Disabled = false;
			lockNode13.Visible = false;
		}
		
		if(gm.highScore >= 600)
		{
			triangleButton3.Disabled = false;
			lockNode14.Visible = false;
		}
		
		if(gm.highScore >= 700)
		{
			triangleButton4.Disabled = false;
			lockNode15.Visible = false;
		}
		
		if(gm.highScore >= 800)
		{
			triangleButton5.Disabled = false;
			lockNode16.Visible = false;
		}
		
		if(gm.highScore >= 900)
		{
			triangleButton6.Disabled = false;
			lockNode17.Visible = false;
		}
		
	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
}
