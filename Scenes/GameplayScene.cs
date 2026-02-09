using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RetroGame.Engine;
using RetroGame.Utils;

namespace RetroGame.Scenes;

public class GameplayScene : Scene
{
    private readonly InputManager _input;
    private readonly Camera2D _camera;
    private readonly Texture2D _pixel;

    public GameplayScene(Game1 game, InputManager input, Camera2D camera) : base(game)
    {
        _input = input;
        _camera = camera;
        _pixel = new Texture2D(game.GraphicsDevice, 1, 1);
        _pixel.SetData([Color.White]);
    }

    public override void Enter()
    {
        // TODO: Initialize gameplay state (player, enemies, etc.)
    }

    public override void Update(GameTime gameTime)
    {
        _camera.Update(gameTime);

        if (_input.IsActionPressed(GameAction.Pause))
        {
            Game.StateManager.ChangeScene("menu");
            return;
        }

        // TODO: Update player, enemies, collision, etc.
    }

    public override void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        // Placeholder: draw a simple message
        DrawText(spriteBatch, "GAMEPLAY - PRESS ESC", 80, 85, RetroPalette.White);
    }

    private void DrawText(SpriteBatch spriteBatch, string text, int x, int y, Color color)
    {
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] == ' ') continue;
            spriteBatch.Draw(_pixel, new Rectangle(x + i * 6, y, 5, 7), color);
        }
    }
}
