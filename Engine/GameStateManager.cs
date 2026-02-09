using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RetroGame.Scenes;

namespace RetroGame.Engine;

public class GameStateManager
{
    private readonly Dictionary<string, Scene> _scenes = new();
    private Scene? _currentScene;
    private string? _currentSceneName;

    public string? CurrentSceneName => _currentSceneName;

    public void RegisterScene(string name, Scene scene)
    {
        _scenes[name] = scene;
    }

    public void ChangeScene(string name)
    {
        if (!_scenes.TryGetValue(name, out var nextScene))
            throw new ArgumentException($"Scene '{name}' not registered.");

        _currentScene?.Exit();
        _currentScene = nextScene;
        _currentSceneName = name;
        _currentScene.Enter();
    }

    public void Update(GameTime gameTime)
    {
        _currentScene?.Update(gameTime);
    }

    public void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        _currentScene?.Draw(spriteBatch, gameTime);
    }
}
