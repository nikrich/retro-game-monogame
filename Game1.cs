using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RetroGame;

public class Game1 : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch = null!;
    private RetroRenderer _retroRenderer = null!;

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
        RetroRenderer.ConfigureGraphics(_graphics);

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _retroRenderer = new RetroRenderer(GraphicsDevice);

        StateManager.RegisterScene("menu", new MenuScene(this));
        StateManager.RegisterScene("gameplay", new GameplayScene(this));
        StateManager.RegisterScene("gameover", new GameOverScene(this));

        StateManager.TransitionTo("menu");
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
        _retroRenderer.BeginDraw();

        _spriteBatch.Begin(
            sortMode: SpriteSortMode.Deferred,
            samplerState: SamplerState.PointClamp,
            transformMatrix: Camera.TransformMatrix);

        StateManager.Draw(_spriteBatch, gameTime);

        _spriteBatch.End();

        _retroRenderer.EndDraw(_spriteBatch);

        base.Draw(gameTime);
    }
}
