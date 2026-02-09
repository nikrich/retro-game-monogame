using System;
using Microsoft.Xna.Framework;

namespace RetroGame.Engine;

public class Camera2D
{
    private Vector2 _position;
    private float _shakeIntensity;
    private float _shakeDuration;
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
            var shakeOffset = Vector2.Zero;
            if (_shakeTimer > 0)
            {
                shakeOffset = new Vector2(
                    (float)(_random.NextDouble() * 2 - 1) * _shakeIntensity,
                    (float)(_random.NextDouble() * 2 - 1) * _shakeIntensity);
            }

            return Matrix.CreateTranslation(
                -_position.X + shakeOffset.X,
                -_position.Y + shakeOffset.Y,
                0f);
        }
    }

    public void Shake(float intensity, float durationSeconds)
    {
        _shakeIntensity = intensity;
        _shakeDuration = durationSeconds;
        _shakeTimer = durationSeconds;
    }

    public void Update(GameTime gameTime)
    {
        if (_shakeTimer > 0)
        {
            _shakeTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            _shakeIntensity *= _shakeTimer / _shakeDuration;

            if (_shakeTimer <= 0)
            {
                _shakeTimer = 0;
                _shakeIntensity = 0;
            }
        }
    }
}
