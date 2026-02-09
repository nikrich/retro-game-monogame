using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RetroGame.Engine;

namespace RetroGame.Scenes;

public class GameplayScene : Scene
{
    public GameplayScene(Game1 game) : base(game) { }

    public override void Enter()
    {
        // TODO: Initialize gameplay state
    }

    public override void Update(GameTime gameTime)
    {
        if (Game.InputManager.IsActionPressed(GameAction.Pause))
        {
            // TODO: Push pause overlay or transition to pause state
        }
    }

    public override void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        // Stub: will be implemented when player/enemy entities are added
    }
}
