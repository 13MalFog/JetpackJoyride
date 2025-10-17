using Godot;
using System;

public partial class Main : Node
{
	CanvasLayer menu;
	RichTextLabel finalScore;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		menu = GetNode<CanvasLayer>("MenuLayer");
		finalScore = GetNode<RichTextLabel>("MenuLayer/VBoxContainer/FinalScore");
	}

	public void OnPlayerDeath()
	{

		GetTree().Paused = true;	
		menu.Visible = true;
	}

	//När retry knappen trycks ned startar spel scenen om
	public void OnRetryButtonPressed()
	{
		GD.Print("Reloading scene");
		GetTree().Paused = false;
		GetTree().CallDeferred("reload_current_scene");

	}

	//När quit knappen trycks ner stänger programmet ner
	public void OnQuit()
	{
		GetTree().Quit();
	}
}
