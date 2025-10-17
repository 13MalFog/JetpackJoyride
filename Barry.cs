using Godot;
using System;

public partial class Barry : CharacterBody2D
{
	[Signal]
	public delegate void OnCollectEventHandler();
	[Export]
	public float JumpVelocity = -100.0f;
	[Export]
	public float maxVelocityy = -300.0f;

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionPressed("ui_accept"))
		{
			velocity.Y += JumpVelocity;
		}

		if (velocity.Y < maxVelocityy)
		{
			velocity.Y = maxVelocityy;
		}

		Velocity = velocity;
		MoveAndSlide();
	}
	public void OnCoinAreaEntered(Area2D body)
	{

		GD.Print(body.Name);
		if (body.Name == "CoinArea")
		{
			body.GetParent().QueueFree();
			EmitSignal(SignalName.OnCollect);
		}
	}
}
