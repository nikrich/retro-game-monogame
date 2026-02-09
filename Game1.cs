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
    private RetroRenderer _retroRenderer = null!;

    public GameStateManager StateManager { get; } = new();
    public InputManager InputManager { get; } = new();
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
        _retroRenderer = new RetroRenderer(_graphics, GraphicsDevice);

        StateManager.RegisterScene("Menu", new MenuScene(this));
        StateManager.RegisterScene("Gameplay", new GameplayScene(this));
        StateManager.RegisterScene("GameOver", new GameOverScene(this));

        StateManager.TransitionTo("Menu");
    }

    protected override void Update(GameTime gameTime)
    {
        InputManager.Update();
        Camera.Update(gameTime);
        StateManager.Update(gameTime);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _retroRenderer.BeginDraw();

        _spriteBatch.Begin(
            samplerState: SamplerState.PointClamp,
            transformMatrix: Camera.TransformMatrix);
        StateManager.Draw(_spriteBatch, gameTime);
        _spriteBatch.End();

        _retroRenderer.EndDraw(_spriteBatch);

        base.Draw(gameTime);
    }
}
