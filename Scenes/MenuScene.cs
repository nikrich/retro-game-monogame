using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RetroGame;

public class MenuScene(Game1 game) : Scene(game)
{
    public override void Enter()
    {
    }

    public override void Update(GameTime gameTime)
    {
        if (Game.Input.IsActionPressed(GameAction.Confirm))
        {
            Game.StateManager.TransitionTo("gameplay");
        }
    }

    public override void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
    }
}
