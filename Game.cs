using Godot;
using System;
using System.IO.Pipes;
using System.Xml.Resolvers;

public partial class Game : Node
{
	Random rand = new Random();

	public float Basespeed = -200f;
	private float elapsedTime = 0f;
	public int coinsCollected = 0;

	[Signal]
	public delegate void OnDeathEventHandler();
	// Skapar en ny signal för om spelaren dör

	Marker2D spawnpoint;
	RoofFloorParallax background;
	RichTextLabel coinCounter;	
	[Export]
	public PackedScene laserObjectScene { get; set; }
	[Export]
	public PackedScene coinSnakeScene { get; set; }
	[Export]
	public PackedScene coinSmileScene{ get; set; }

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		spawnpoint = GetNode<Marker2D>("laserObjectSpawn");
		background = GetNode<RoofFloorParallax>("RoofFloor");
		coinCounter = GetNode<RichTextLabel>("amountCoinsCollected");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		elapsedTime += (float)delta;
		background.speed = Basespeed + (-15 * (elapsedTime / 6f));
	}

	// Gör en funktion för då timer tiden tar slut och spawnar då ett hinder
	public void OnSpawnTimerTimeout()
	{
		var laserObject = laserObjectScene.Instantiate<LaserObject>();
		Random rand = new Random();
		int offset1 = rand.Next(310) - 160;
		var position = spawnpoint.Position;
		position.Y += offset1;
		laserObject.Position = position;
		laserObject.speed = Basespeed + (-15 * (elapsedTime / 6f));
		laserObject.OnHit += OnDeathAreaBodyEntered;
		AddChild(laserObject);
	}
	//Gör en funktion för då timern tar slut och spawnar en coin scen
	public void onCoinSpawnTimerTimeout()
	{
		var scenes = new PackedScene[] { coinSnakeScene, coinSmileScene };
		int randomScene = rand.Next(scenes.Length);
		var chosenScene = scenes[randomScene];

		var coin = chosenScene.Instantiate<Node2D>();

		int offset2 = rand.Next(310) - 160;
		var position = spawnpoint.Position;
		position.Y += offset2;
		coin.Position = position;

		//speed = Basespeed + (-15 * (elapsedTime/2));

		if (coin is CoinSnake coinSnake)
		{
			coinSnake.speed = Basespeed + (-15 * (elapsedTime / 6f));
		}
		else if(coin is CoinSmile coinSmile)
        {
            coinSmile.speed = Basespeed + (-15 * (elapsedTime / 6f));
        }

		AddChild(coin);
    }

	public void OnDeathAreaBodyEntered(Barry body)
	{
		EmitSignal(SignalName.OnDeath);
	}

	public void OnBarryCollect()
    {
		coinsCollected++;
		coinCounter.Text = "Coins collected: " + coinsCollected.ToString();
		GD.Print(coinsCollected);
    }
}
