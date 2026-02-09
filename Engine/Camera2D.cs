using System;
using Microsoft.Xna.Framework;

namespace RetroGame;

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
            if (_shakeTimer > 0f)
            {
                var progress = _shakeTimer / _shakeDuration;
                var currentIntensity = _shakeIntensity * progress;
                shakeOffset = new Vector2(
                    (float)(_random.NextDouble() * 2 - 1) * currentIntensity,
                    (float)(_random.NextDouble() * 2 - 1) * currentIntensity
                );
            }

            var offset = -_position + shakeOffset;
            return Matrix.CreateTranslation(new Vector3(
                MathF.Round(offset.X),
                MathF.Round(offset.Y),
                0f));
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
        if (_shakeTimer > 0f)
        {
            _shakeTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (_shakeTimer < 0f)
                _shakeTimer = 0f;
        }
    }
}
