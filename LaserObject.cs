using Godot;
using System;

public partial class LaserObject : StaticBody2D
{
	[Signal]
	public delegate void OnHitEventHandler(Barry body);
	//Skapar en signal för när hinder träffar spelaren

	[Export]
	public float speed = 0;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		var position = Position;
		position.X += speed * (float)delta;
		Position = position;
	}

	//Despawnar hinder när de är utanför skärmen
	public void OnScreenExited()
	{
		QueueFree();
		GD.Print("Despawn laser object");
	}

	public void OnDeathAreaBodyEntered(Node2D body)
	{
		if (body is Barry)
		{
			EmitSignal(SignalName.OnHit, body);	
		}
	}
}
