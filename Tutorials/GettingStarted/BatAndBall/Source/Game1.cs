using System;
using System.Diagnostics;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
#if NATIVE
using Microsoft.Xna.Framework.Storage;
#endif
namespace BatAndBall;

public class Game1 : Microsoft.Xna.Framework.Game
{
    private const float BatSpeed = 400f;  // Pixels each second.
    private const float BallSpeed = 300f; // Pixels each second.
    private const string SaveContainerName = "SaveData";
    private const string ProgressFileName = "progress";

    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _batTexture;
    private Texture2D _ballTexture;
    private SpriteFont _scoreFont;
    private SoundEffect _hitSound;
#if NATIVE
    private StorageDevice _storage;
#endif

    private Vector2 _leftBat;
    private Vector2 _rightBat;
    private Vector2 _ballPosition;
    private Vector2 _ballVelocity;
    private int _leftScore;
    private int _rightScore;
    private int _currentLevel;
    private int _highScore;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here
        LoadGame();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here
        _batTexture = Content.Load<Texture2D>("bat");
        _ballTexture = Content.Load<Texture2D>("ball");
        _scoreFont = Content.Load<SpriteFont>("Fonts/Score");
        _hitSound = Content.Load<SoundEffect>("hit");

        // Put the bats at the left and right edges, in the middle of the screen.
        Rectangle screen = GraphicsDevice.Viewport.Bounds;
        float batY = (screen.Height - _batTexture.Height) / 2f;
        _leftBat = new Vector2(20, batY);
        _rightBat = new Vector2(screen.Width - 20 - _batTexture.Width, batY);

        // Serve the ball toward player 2.
        ResetBall(1);
    }

    protected override void UnloadContent()
    {
#if NATIVE
        _storage?.Dispose();
        _storage = null;
#endif
        base.UnloadContent();
    }

    protected override void Update(GameTime gameTime)
    {
#if !__IOS__
        // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
        // (iOS does not allow programmatically closing an app.)
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
#endif

        KeyboardState keyboard = Keyboard.GetState();
        float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Rectangle screen = GraphicsDevice.Viewport.Bounds;

        // Move the bats. Player 1 uses W and S. Player 2 uses Up and Down.
        _leftBat.Y += GetDirection(keyboard, Keys.W, Keys.S) * BatSpeed * elapsed;
        _rightBat.Y += GetDirection(keyboard, Keys.Up, Keys.Down) * BatSpeed * elapsed;
        _leftBat.Y = MathHelper.Clamp(_leftBat.Y, 0, screen.Height - _batTexture.Height);
        _rightBat.Y = MathHelper.Clamp(_rightBat.Y, 0, screen.Height - _batTexture.Height);

        // Move the ball.
        _ballPosition += _ballVelocity * elapsed;

        // Bounce the ball off the top and bottom edges.
        if ((_ballPosition.Y < 0 && _ballVelocity.Y < 0) ||
            (_ballPosition.Y > screen.Height - _ballTexture.Height && _ballVelocity.Y > 0))
        {
            _ballVelocity.Y = -_ballVelocity.Y;
            _hitSound.Play(0.5f, -0.5f, 0f); // Half volume, lower pitch.
        }

        // Bounce the ball off a bat.
        if (_ballVelocity.X < 0 && GetBounds(_ballPosition, _ballTexture).Intersects(GetBounds(_leftBat, _batTexture)))
        {
            HitBall(_leftBat);
        }
        else if (_ballVelocity.X > 0 && GetBounds(_ballPosition, _ballTexture).Intersects(GetBounds(_rightBat, _batTexture)))
        {
            HitBall(_rightBat);
        }

        // Serve again when the ball goes off the left or right edge.
        if (_ballPosition.X < -_ballTexture.Width)
        {
            _rightScore++; // Player 2 gets a point.
            ResetBall(-1);
        }
        else if (_ballPosition.X > screen.Width)
        {
            _leftScore++; // Player 1 gets a point.
            ResetBall(1);
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin();

        // Draw a gray dotted line down the middle, to show the two sides.
        int middle = GraphicsDevice.Viewport.Width / 2;
        for (int y = 5; y < GraphicsDevice.Viewport.Height; y += 20)
        {
            _spriteBatch.Draw(_ballTexture, new Rectangle(middle - 4, y, 8, 8), Color.White * 0.2f);
        }

        _spriteBatch.Draw(_batTexture, _leftBat, Color.White);
        _spriteBatch.Draw(_batTexture, _rightBat, Color.White);
        _spriteBatch.Draw(_ballTexture, _ballPosition, Color.White);

        // Draw the score in the middle, at the top of the screen.
        string score = $"{_leftScore}    {_rightScore}";
        Vector2 scoreSize = _scoreFont.MeasureString(score);
        Vector2 scorePosition = new Vector2((GraphicsDevice.Viewport.Width - scoreSize.X) / 2, 20);
        _spriteBatch.DrawString(_scoreFont, score, scorePosition, Color.White);

        _spriteBatch.End();

        base.Draw(gameTime);
    }

    // Returns -1 to move up, 1 to move down, or 0 to stay.
    private static float GetDirection(KeyboardState keyboard, Keys up, Keys down)
    {
        if (keyboard.IsKeyDown(up))
        {
            return -1;
        }

        if (keyboard.IsKeyDown(down))
        {
            return 1;
        }

        return 0;
    }

    private void ResetBall(int direction)
    {
        Rectangle screen = GraphicsDevice.Viewport.Bounds;
        _ballPosition = new Vector2(screen.Width - _ballTexture.Width, screen.Height - _ballTexture.Height) / 2f;

        // Start with a random vertical speed, so that each serve is different.
        float verticalSpeed = (Random.Shared.NextSingle() - 0.5f) * BallSpeed;
        _ballVelocity = new Vector2(direction * BallSpeed, verticalSpeed);

        // Play the sound one octave lower for each serve.
        _hitSound.Play(1f, -1f, 0f);
    }

    // Returns the rectangle that a texture covers at a position.
    private static Rectangle GetBounds(Vector2 position, Texture2D texture)
    {
        return new Rectangle((int)position.X, (int)position.Y, texture.Width, texture.Height);
    }

    private void HitBall(Vector2 bat)
    {
        // Send the ball back 5% faster.
        _ballVelocity.X = -_ballVelocity.X * 1.05f;

        // Change the angle. A hit near the end of the bat gives a steeper angle.
        float ballCenter = _ballPosition.Y + _ballTexture.Height / 2f;
        float batCenter = bat.Y + _batTexture.Height / 2f;
        _ballVelocity.Y = (ballCenter - batCenter) * 6f;

        _hitSound.Play();
    }

#if NATIVE
    // Opens the container for save data. Returns null if it cannot open.
    private StorageContainer GetSaveContainer()
    {
        if (_storage == null)
        {
            _storage = new StorageDevice("MyGame");
        }

        // Ensure we have at least 1 MB of storage space available.
        return _storage.OpenContainer(SaveContainerName, 1 * 1024 * 1024);
    }
#endif

    // Method to serialize and save the game state.
    private void SaveGame()
    {
        try
        {
#if NATIVE
            using (StorageContainer container = GetSaveContainer())
            {
                if (container == null)
                {
                    ShowSaveError("Could not open the save container.");
                    return;
                }

                Stream stream = container.OpenFile(ProgressFileName, FileMode.Create);
                using (BinaryWriter writer = new BinaryWriter(stream))
                {
                    writer.Write(_currentLevel);
                    writer.Write(_highScore);
                }

                // Write the changes to storage.
                container.Commit();
            }
#else
            //Save the old way for non-native platforms.
#endif
        }
        catch (Exception ex)
        {
            ShowSaveError($"Could not save the game: {ex.Message}");
        }
    }

    // Clunky method to show any errors related to saving the game. - Replace!
    private void ShowSaveError(string errorText)
    {
        Debug.WriteLine(errorText);
    }

    // Method to load the game state from storage.
    private void LoadGame()
    {
        try
        {
#if NATIVE
            using (StorageContainer container = GetSaveContainer())
            {
                if (container != null && container.FileExists(ProgressFileName))
                {
                    Stream stream = container.OpenFile(ProgressFileName, FileMode.Open);
                    using (BinaryReader reader = new BinaryReader(stream))
                    {
                        _currentLevel = reader.ReadInt32();
                        _highScore = reader.ReadInt32();
                    }

                    // The save data loaded.
                    return;
                }
            }
#else
            //Load the old way for non-native platforms.
#endif            
        }
        catch (Exception ex)
        {
            ShowSaveError($"Could not load the game: {ex.Message}");
        }

        // There is no save data, or it could not be read. Use the defaults.
        LoadDefaultSaveState();
    }

    // Method to set the default game state when no save data is available.
    private void LoadDefaultSaveState()
    {
        _currentLevel = 1;
        _highScore = 0;
    }
}