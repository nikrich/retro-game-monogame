using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RetroGame.Engine;
using RetroGame.Scenes;
using RetroGame.Utils;

namespace RetroGame;

public class Game1 : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch = null!;
    private RetroRenderer _renderer = null!;

    public InputManager Input { get; } = new();
    public GameStateManager StateManager { get; } = new();
    public Camera2D Camera { get; } = new();

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = false;
        Window.AllowUserResizing = true;
        Window.Title = "RetroGame";
    }

    protected override void Initialize()
    {
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _renderer = new RetroRenderer(_graphics, GraphicsDevice);

        // Register scenes
        StateManager.RegisterScene("menu", new MenuScene(this, Input));
        StateManager.RegisterScene("gameplay", new GameplayScene(this, Input, Camera));
        StateManager.RegisterScene("gameover", new GameOverScene(this, Input));

        // Start at menu
        StateManager.ChangeScene("menu");
    }

    protected override void Update(GameTime gameTime)
    {
        Input.Update();
        Camera.Update(gameTime);
        StateManager.Update(gameTime);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _renderer.BeginDraw();

        _spriteBatch.Begin(
            samplerState: SamplerState.PointClamp,
            transformMatrix: Camera.TransformMatrix
        );
        StateManager.Draw(_spriteBatch, gameTime);
        _spriteBatch.End();

        _renderer.EndDraw(_spriteBatch);

        base.Draw(gameTime);
    }
}
