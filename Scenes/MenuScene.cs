using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RetroGame.Engine;
using RetroGame.Utils;

namespace RetroGame.Scenes;

public class MenuScene : Scene
{
    private readonly InputManager _input;
    private readonly Texture2D _pixel;
    private int _selectedOption;
    private readonly string[] _options = ["Start Game", "Quit"];

    public MenuScene(Game1 game, InputManager input) : base(game)
    {
        _input = input;
        _pixel = new Texture2D(game.GraphicsDevice, 1, 1);
        _pixel.SetData([Color.White]);
    }

    public override void Enter()
    {
        _selectedOption = 0;
    }

    public override void Update(GameTime gameTime)
    {
        if (_input.IsActionPressed(GameAction.MoveUp))
            _selectedOption = (_selectedOption - 1 + _options.Length) % _options.Length;

        if (_input.IsActionPressed(GameAction.MoveDown))
            _selectedOption = (_selectedOption + 1) % _options.Length;

        if (_input.IsActionPressed(GameAction.Confirm))
        {
            switch (_selectedOption)
            {
                case 0:
                    Game.StateManager.ChangeScene("gameplay");
                    break;
                case 1:
                    Game.Exit();
                    break;
            }
        }
    }

    public override void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        // Title
        DrawText(spriteBatch, "RETRO GAME", RetroRenderer.InternalWidth / 2 - 50, 40, RetroPalette.Yellow);

        // Menu options
        for (int i = 0; i < _options.Length; i++)
        {
            var color = i == _selectedOption ? RetroPalette.MenuHighlight : RetroPalette.MenuText;
            var prefix = i == _selectedOption ? "> " : "  ";
            DrawText(spriteBatch, prefix + _options[i], RetroRenderer.InternalWidth / 2 - 50, 90 + i * 20, color);
        }
    }

    private void DrawText(SpriteBatch spriteBatch, string text, int x, int y, Color color)
    {
        // Placeholder: draw each character as a small colored rectangle
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] == ' ') continue;
            spriteBatch.Draw(_pixel, new Rectangle(x + i * 6, y, 5, 7), color);
        }
    }
}
