using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace RetroGame.Scenes;

public abstract class Scene
{
    protected Game1 Game { get; }

    protected Scene(Game1 game)
    {
        Game = game;
    }

    public virtual void Enter() { }

    public virtual void Exit() { }

    public abstract void Update(GameTime gameTime);

    public abstract void Draw(SpriteBatch spriteBatch, GameTime gameTime);
}
