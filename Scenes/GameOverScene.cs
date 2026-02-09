using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RetroGame.Engine;
using RetroGame.Utils;

namespace RetroGame.Scenes;

public class GameOverScene : Scene
{
    private readonly InputManager _input;
    private readonly Texture2D _pixel;

    public GameOverScene(Game1 game, InputManager input) : base(game)
    {
        _input = input;
        _pixel = new Texture2D(game.GraphicsDevice, 1, 1);
        _pixel.SetData([Color.White]);
    }

    public override void Enter()
    {
        // TODO: Display final score, wave reached
    }

    public override void Update(GameTime gameTime)
    {
        if (_input.IsActionPressed(GameAction.Confirm))
        {
            Game.StateManager.ChangeScene("menu");
        }
    }

    public override void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        DrawText(spriteBatch, "GAME OVER", RetroRenderer.InternalWidth / 2 - 27, 70, RetroPalette.Red);
        DrawText(spriteBatch, "PRESS ENTER", RetroRenderer.InternalWidth / 2 - 33, 100, RetroPalette.White);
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
