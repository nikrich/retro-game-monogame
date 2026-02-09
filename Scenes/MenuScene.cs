using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RetroGame.Engine;
using RetroGame.Utils;

namespace RetroGame.Scenes;

public class MenuScene : Scene
{
    private int _selectedOption;
    private readonly string[] _menuOptions = ["Start Game", "Quit"];

    public MenuScene(Game1 game) : base(game) { }

    public override void Enter()
    {
        _selectedOption = 0;
    }

    public override void Update(GameTime gameTime)
    {
        var input = Game.InputManager;

        if (input.IsActionPressed(GameAction.MoveUp))
            _selectedOption = (_selectedOption - 1 + _menuOptions.Length) % _menuOptions.Length;

        if (input.IsActionPressed(GameAction.MoveDown))
            _selectedOption = (_selectedOption + 1) % _menuOptions.Length;

        if (input.IsActionPressed(GameAction.Confirm))
        {
            switch (_selectedOption)
            {
                case 0:
                    Game.StateManager.TransitionTo("Gameplay");
                    break;
                case 1:
                    Game.Exit();
                    break;
            }
        }
    }

    public override void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        // Stub: will be fully implemented in RETRO-006 (UI story)
        // For now, just clear with background color
    }
}
