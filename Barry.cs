using Godot;
using System;

public partial class Barry : CharacterBody2D
{
	[Signal]
	public delegate void OnCollectEventHandler();
	[Export]
	public float JumpVelocity = -45.0f;
	[Export]
	public float maxVelocityy = -300.0f;
	[Export]
	public float maxYVelocity = 400f;

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Handle Jump.
		if (Input.IsActionPressed("ui_accept"))
		{
			velocity.Y += JumpVelocity;
		}
        else
        {
            velocity += GetGravity() * ((float)delta*1.5f);
        }

		if (velocity.Y < maxVelocityy)
		{
			velocity.Y = maxVelocityy;
		}

		if(velocity.Y > maxYVelocity)
        {
			velocity.Y = maxYVelocity;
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
