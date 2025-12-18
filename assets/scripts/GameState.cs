using Godot;
using System;

public partial class GameState : Node
{
	public static bool showMainMenu = true;
	public static Texture2D chosenTexture;
	public static bool gameRestarted = false;
	
	static AudioStreamPlayer soundPlayer;

	static AudioStream selectSound;
	static AudioStream deathSound;
	static AudioStream scoreSound;

	public override void _Ready()
	{
	
		soundPlayer = new AudioStreamPlayer();
		AddChild(soundPlayer);
		
		selectSound = GD.Load<AudioStream>("res://assets/audio/select.wav");
		deathSound = GD.Load<AudioStream>("res://assets/audio/death.wav");
		scoreSound  = GD.Load<AudioStream>("res://assets/audio/addScore.wav");
	}

	public static void playSelectSound()
	{
		soundPlayer.Stream = selectSound;
		soundPlayer.Play();
	}

	public static void playDeathSound()
	{
		soundPlayer.Stream = deathSound;
		soundPlayer.Play();
	}
	
	public static void playScoreSound()
	{
		soundPlayer.Stream = scoreSound;
		soundPlayer.Play();
	}
	
	
	
	
}
