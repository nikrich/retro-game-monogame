using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RetroGame;

public class GameStateManager
{
    private readonly Dictionary<string, Scene> _scenes = [];
    private Scene? _currentScene;
    private Scene? _pendingScene;

    public Scene? CurrentScene => _currentScene;

    public void RegisterScene(string name, Scene scene)
    {
        _scenes[name] = scene;
    }

    public void TransitionTo(string sceneName)
    {
        if (!_scenes.TryGetValue(sceneName, out var scene))
            throw new ArgumentException($"Scene '{sceneName}' not registered.", nameof(sceneName));

        _pendingScene = scene;
    }

    public void Update(GameTime gameTime)
    {
        if (_pendingScene is not null)
        {
            _currentScene?.Exit();
            _currentScene = _pendingScene;
            _pendingScene = null;
            _currentScene.Enter();
        }

        _currentScene?.Update(gameTime);
    }

    public void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        _currentScene?.Draw(spriteBatch, gameTime);
    }
}
