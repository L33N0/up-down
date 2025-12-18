using Godot;
using System;

public partial class GameManager : Node
{	
	public int score = 0;
	public int highScore;
	
	int difficultyInt = 0;
	int difficutyScoreChecker;
	
	
	ConfigFile config;
	Error err;
	string configFilePath = "user://data.cfg";
	
	Label scoreLabel;
	Label highScoreLabel;
	Button gravSwapButton;
	Button playButton;
	Button characterSelectButton;
	Button replayButton;
	Button homeButton;
	TextureRect buttonTexture;
	Player player;
	Texture2D upTexture;
	Texture2D downTexture;
	CanvasLayer inGameUI;
	MarginContainer mainMenu;
	MarginContainer deathMenu;
	CharacterMenu characterMenu;
	Sprite2D playerSprite;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{	
		config = new ConfigFile();
		
		playerSprite = GetTree().Root.GetNode<Sprite2D>("Game/Player/Sprite2D");
		
		deathMenu = GetNode<MarginContainer>("DeathMenu");
		mainMenu = GetNode<MarginContainer>("MainMenu");
		characterMenu = GetNode<CharacterMenu>("CharacterMenu");
		inGameUI = GetNode<CanvasLayer>("inGameUI");
		gravSwapButton = GetNode<Button>("inGameUI/GravSwapButton");
		characterSelectButton = GetNode<Button>("MainMenu/VBoxContainer/HBoxContainer/CharacterSelect");
		playButton = GetNode<Button>("MainMenu/VBoxContainer/HBoxContainer/Play");
		replayButton = GetNode<Button>("DeathMenu/DeathMenuContainer/VBoxContainer/HBoxContainer/Replay");
		homeButton = GetNode<Button>("DeathMenu/DeathMenuContainer/VBoxContainer/HBoxContainer/Home");
		scoreLabel = GetNode<Label>("inGameUI/ScoreUI/ScoreContainer/Score");
		highScoreLabel = GetNode<Label>("MainMenu/VBoxContainer/HighScore");
		buttonTexture = GetNode<TextureRect>("inGameUI/GravSwapButton/TextureRect");
		player = GetTree().Root.GetNode<Player>("Game/Player");
		upTexture = (Texture2D)GD.Load("res://assets/sprites/up.png");
		downTexture = (Texture2D)GD.Load("res://assets/sprites/down.png");
		gravSwapButton.Pressed += OnButtonPressed;
		playButton.Pressed += PlayButtonPressed;
		replayButton.Pressed += ReplayButtonPressed;
		homeButton.Pressed += HomeButtonPressed;
		characterSelectButton.Pressed += CharacterSelectButtonPressed;
		
		if(GameState.chosenTexture!=null)
		{
			playerSprite.Texture = GameState.chosenTexture;
		}
		else
		{
			playerSprite.Texture = (Texture2D)GD.Load("res://assets/player/squares/white_sqr.png");
		}
		
		mainMenu.Visible = false;
		deathMenu.Visible = false;
		characterMenu.Visible = false;
		
		LoadHighScore();
		highScoreLabel.Text = "High Score: " + highScore;
		characterMenu.CheckUnlocks();
		
		if(GameState.showMainMenu)
		{
			ShowMenu();
		}
		
		if(GameState.gameRestarted)
		{
			GameState.gameRestarted = false;
			GameState.playSelectSound();
			
		}
		
	}

	public override void _PhysicsProcess(double delta)
	{	
		if (Input.IsActionJustPressed("GravSwap") && !player.isDead)
		{
			player.gravSwap();
		}
	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(player.isDead)
	   	ShowDeathMenu();
		
		if(score > highScore)
		{
			highScore=score;
			SaveHighScore();
		}
	   
		
		if (player.gravity < 0)
		{
			buttonTexture.Texture = upTexture;
		}
		else
		{
			buttonTexture.Texture = downTexture;
		}
		
		UpdateDifficulty();
	}
	
	private void SaveHighScore()
	{
		config.SetValue("Scores", "high_score", highScore);
	   
		err = config.Save(configFilePath);
		
		if (err == Error.Ok)
			GD.Print("High score saved successfully!");
		else
			GD.Print("Error saving high score.");
	}
	
	private void LoadHighScore()
	{
		err = config.Load(configFilePath);
		
		if (err == Error.Ok)
		{
			highScore = (int)config.GetValue("Scores", "high_score", 0);   
		}
	}
	
	private void ShowMenu()
	{
		GetTree().Paused = true;
		inGameUI.Visible = false;
		mainMenu.Visible = true;
	}
	
	private void StartGame()
	{
		GetTree().Paused = false;	
		inGameUI.Visible = true;
		mainMenu.Visible = false;
	}
	
	private void ShowDeathMenu()
	{
		inGameUI.Visible = false;
		deathMenu.Visible = true;
	}
	
	
	private void OnButtonPressed()
	{
		if(!player.isDead)
	   player.gravSwap();
	}
	
	private void PlayButtonPressed()
	{
		StartGame();
		GameState.playSelectSound();
	}
	
	private void ReplayButtonPressed()
	{
		GameState.showMainMenu = false;
		GetTree().ReloadCurrentScene();
		GameState.playSelectSound();
	}
	
	private void HomeButtonPressed()
	{
		GameState.gameRestarted = true;
		GameState.showMainMenu = true;
		GetTree().ReloadCurrentScene();
	}
	
	private void CharacterSelectButtonPressed()
	{
		GameState.playSelectSound();
		characterMenu.Visible = true;
		mainMenu.Visible = false;
	}
	
	public void AddScore()
	{
		GameState.playScoreSound();
		score++;
		scoreLabel.Text = score.ToString();
	}
	

	private void UpdateDifficulty()
	{
		difficutyScoreChecker = score/10;
		
		if(difficutyScoreChecker > difficultyInt)
			{
				difficultyInt = difficutyScoreChecker;
				Engine.TimeScale += 0.006;
			}
			
		
	}
	
}
