using Godot;
using System;
using System.ComponentModel;


public partial class RoofFloorParallax : Parallax2D
{
	[Export]
	public float speed = 0;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Autoscroll = new Vector2(speed, 0);
	}
}
