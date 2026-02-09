using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RetroGame.Engine;

namespace RetroGame.Scenes;

public class GameOverScene : Scene
{
    public GameOverScene(Game1 game) : base(game) { }

    public override void Enter()
    {
        // TODO: Record score, display game over state
    }

    public override void Update(GameTime gameTime)
    {
        if (Game.InputManager.IsActionPressed(GameAction.Confirm))
        {
            Game.StateManager.TransitionTo("Menu");
        }
    }

    public override void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        // Stub: will be fully implemented in RETRO-006 (UI story)
    }
}
