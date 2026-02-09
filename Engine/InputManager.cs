using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace RetroGame;

public enum GameAction
{
    MoveUp,
    MoveDown,
    MoveLeft,
    MoveRight,
    Shoot,
    Pause,
    Confirm
}

public class InputManager
{
    private static readonly Dictionary<GameAction, Keys[]> _keyboardMap = new()
    {
        [GameAction.MoveUp] = [Keys.W, Keys.Up],
        [GameAction.MoveDown] = [Keys.S, Keys.Down],
        [GameAction.MoveLeft] = [Keys.A, Keys.Left],
        [GameAction.MoveRight] = [Keys.D, Keys.Right],
        [GameAction.Shoot] = [Keys.Space],
        [GameAction.Pause] = [Keys.Escape],
        [GameAction.Confirm] = [Keys.Enter, Keys.Space],
    };

    private static readonly Dictionary<GameAction, Buttons[]> _gamepadMap = new()
    {
        [GameAction.MoveUp] = [Buttons.DPadUp, Buttons.LeftThumbstickUp],
        [GameAction.MoveDown] = [Buttons.DPadDown, Buttons.LeftThumbstickDown],
        [GameAction.MoveLeft] = [Buttons.DPadLeft, Buttons.LeftThumbstickLeft],
        [GameAction.MoveRight] = [Buttons.DPadRight, Buttons.LeftThumbstickRight],
        [GameAction.Shoot] = [Buttons.A],
        [GameAction.Pause] = [Buttons.Start],
        [GameAction.Confirm] = [Buttons.A, Buttons.Start],
    };

    private KeyboardState _currentKeyboard;
    private KeyboardState _previousKeyboard;
    private GamePadState _currentGamepad;
    private GamePadState _previousGamepad;

    public void Update()
    {
        _previousKeyboard = _currentKeyboard;
        _previousGamepad = _currentGamepad;
        _currentKeyboard = Keyboard.GetState();
        _currentGamepad = GamePad.GetState(PlayerIndex.One);
    }

    public bool IsActionDown(GameAction action)
    {
        if (_keyboardMap.TryGetValue(action, out var keys))
        {
            foreach (var key in keys)
            {
                if (_currentKeyboard.IsKeyDown(key))
                    return true;
            }
        }

        if (_gamepadMap.TryGetValue(action, out var buttons))
        {
            foreach (var button in buttons)
            {
                if (_currentGamepad.IsButtonDown(button))
                    return true;
            }
        }

        return false;
    }

    public bool IsActionPressed(GameAction action)
    {
        if (_keyboardMap.TryGetValue(action, out var keys))
        {
            foreach (var key in keys)
            {
                if (_currentKeyboard.IsKeyDown(key) && !_previousKeyboard.IsKeyDown(key))
                    return true;
            }
        }

        if (_gamepadMap.TryGetValue(action, out var buttons))
        {
            foreach (var button in buttons)
            {
                if (_currentGamepad.IsButtonDown(button) && !_previousGamepad.IsButtonDown(button))
                    return true;
            }
        }

        return false;
    }

    public Vector2 GetMovementVector()
    {
        var movement = Vector2.Zero;

        if (IsActionDown(GameAction.MoveUp)) movement.Y -= 1f;
        if (IsActionDown(GameAction.MoveDown)) movement.Y += 1f;
        if (IsActionDown(GameAction.MoveLeft)) movement.X -= 1f;
        if (IsActionDown(GameAction.MoveRight)) movement.X += 1f;

        // Normalize diagonal movement
        if (movement.LengthSquared() > 0f)
            movement.Normalize();

        // Also factor in analog stick
        var stick = _currentGamepad.ThumbSticks.Left;
        if (stick.LengthSquared() > 0.04f) // Dead zone
        {
            movement = new Vector2(stick.X, -stick.Y); // Y is inverted on gamepad
        }

        return movement;
    }
}
