using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace idkmono;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    // Grid config
    private const int CellSize = 24;
    private const int GridCols = 32;
    private const int GridRows = 24;

    // Movement timing: seconds per step
    private const float MoveInterval = 0.15f;
    private float _moveTimer = 0f;

    // Snake representation: list of points on grid
    private List<Point> _snake;

    // Current movement direction
    private Point _direction;

    // Food position
    private Point _food;

    // Random for food spawning
    private Random _random = new();

    // Colors
    private Texture2D _cellTexture;

    //start again - enum
    public enum GameState
{
    Playing,
    GameOver
}

    private GameState _currentGameState = GameState.Playing;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        _graphics.PreferredBackBufferWidth = GridCols * CellSize;
        _graphics.PreferredBackBufferHeight = GridRows * CellSize;
    }

    protected override void Initialize()
    {
        // Initialize snake starting in middle of grid with length 3
        _snake = new List<Point>
        {
            new Point(GridCols / 2, GridRows / 2),
            new Point(GridCols / 2 - 1, GridRows / 2),
            new Point(GridCols / 2 - 2, GridRows / 2)
        };

        _direction = new Point(1, 0); // moving to the right initially

        SpawnFood();

        base.Initialize();
    }
    

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // Create a simple 1x1 white texture for cells and scale when drawing
        _cellTexture = new Texture2D(GraphicsDevice, 1, 1);
        _cellTexture.SetData(new[] { Color.White });
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
            Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        HandleInput();

        // Movement timer update
        _moveTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (_moveTimer >= MoveInterval)
        {
            MoveSnake();
            _moveTimer = 0f;
        }

        base.Update(gameTime);
    }

    private void HandleInput()
    {
        KeyboardState keyboard = Keyboard.GetState();

        if (keyboard.IsKeyDown(Keys.Up) && _direction != new Point(0, 1))
            _direction = new Point(0, -1);
        else if (keyboard.IsKeyDown(Keys.Down) && _direction != new Point(0, -1))
            _direction = new Point(0, 1);
        else if (keyboard.IsKeyDown(Keys.Left) && _direction != new Point(1, 0))
            _direction = new Point(-1, 0);
        else if (keyboard.IsKeyDown(Keys.Right) && _direction != new Point(-1, 0))
            _direction = new Point(1, 0);
    }

    private void MoveSnake()
    {
        // New head position based on direction
        Point newHead = new Point(_snake[0].X + _direction.X, _snake[0].Y + _direction.Y);

        // Check collisions with walls
        if (newHead.X < 0 || newHead.X >= GridCols || newHead.Y < 0 || newHead.Y >= GridRows)
        {
            // Game over
            _currentGameState = GameState.GameOver;
            return;
        }

        // Check collisions with itself
        if (_snake.Contains(newHead))
        {
            // Game over
            Exit();
            return;
        }

        // Add new head
        _snake.Insert(0, newHead);

        // Check if food eaten
        if (newHead == _food)
        {
            SpawnFood(); // spawn new food
        }
        else
        {
            // Remove tail (move forward without growing)
            _snake.RemoveAt(_snake.Count - 1);
        }
    }

    private void SpawnFood()
    {
        Point position;
        do
        {
            position = new Point(_random.Next(GridCols), _random.Next(GridRows));
        } while (_snake.Contains(position)); // avoid spawning on snake

        _food = position;
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin();

        // Draw snake
        foreach (var segment in _snake)
        {
            _spriteBatch.Draw(_cellTexture, new Rectangle(segment.X * CellSize, segment.Y * CellSize, CellSize, CellSize), Color.White);
        }

        // Draw food
        _spriteBatch.Draw(_cellTexture, new Rectangle(_food.X * CellSize, _food.Y * CellSize, CellSize, CellSize), Color.Red);

        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
