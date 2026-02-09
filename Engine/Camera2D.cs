using System;
using Microsoft.Xna.Framework;

namespace RetroGame.Engine;

public class Camera2D
{
    private Vector2 _position;
    private float _shakeIntensity;
    private float _shakeTimer;
    private readonly Random _random = new();

    public Vector2 Position
    {
        get => _position;
        set => _position = value;
    }

    public Matrix TransformMatrix
    {
        get
        {
            var offset = Vector2.Zero;
            if (_shakeTimer > 0f)
            {
                offset = new Vector2(
                    (float)(_random.NextDouble() * 2 - 1) * _shakeIntensity,
                    (float)(_random.NextDouble() * 2 - 1) * _shakeIntensity
                );
            }

            return Matrix.CreateTranslation(
                -_position.X + offset.X,
                -_position.Y + offset.Y,
                0f
            );
        }
    }

    public void Shake(float intensity, float durationSeconds)
    {
        _shakeIntensity = intensity;
        _shakeTimer = durationSeconds;
    }

    public void Update(GameTime gameTime)
    {
        if (_shakeTimer > 0f)
        {
            _shakeTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (_shakeTimer <= 0f)
            {
                _shakeTimer = 0f;
                _shakeIntensity = 0f;
            }
        }
    }
}
