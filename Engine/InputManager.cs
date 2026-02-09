using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace RetroGame.Engine;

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
    private KeyboardState _currentKeyboard;
    private KeyboardState _previousKeyboard;
    private GamePadState _currentGamePad;
    private GamePadState _previousGamePad;

    private static readonly Dictionary<GameAction, Keys[]> KeyboardBindings = new()
    {
        [GameAction.MoveUp] = [Keys.W, Keys.Up],
        [GameAction.MoveDown] = [Keys.S, Keys.Down],
        [GameAction.MoveLeft] = [Keys.A, Keys.Left],
        [GameAction.MoveRight] = [Keys.D, Keys.Right],
        [GameAction.Shoot] = [Keys.Space],
        [GameAction.Pause] = [Keys.Escape],
        [GameAction.Confirm] = [Keys.Enter, Keys.Space],
    };

    private static readonly Dictionary<GameAction, Buttons[]> GamePadBindings = new()
    {
        [GameAction.MoveUp] = [Buttons.DPadUp, Buttons.LeftThumbstickUp],
        [GameAction.MoveDown] = [Buttons.DPadDown, Buttons.LeftThumbstickDown],
        [GameAction.MoveLeft] = [Buttons.DPadLeft, Buttons.LeftThumbstickLeft],
        [GameAction.MoveRight] = [Buttons.DPadRight, Buttons.LeftThumbstickRight],
        [GameAction.Shoot] = [Buttons.A],
        [GameAction.Pause] = [Buttons.Start],
        [GameAction.Confirm] = [Buttons.A, Buttons.Start],
    };

    public void Update()
    {
        _previousKeyboard = _currentKeyboard;
        _previousGamePad = _currentGamePad;
        _currentKeyboard = Keyboard.GetState();
        _currentGamePad = GamePad.GetState(PlayerIndex.One);
    }

    public bool IsActionDown(GameAction action)
    {
        if (KeyboardBindings.TryGetValue(action, out var keys))
        {
            foreach (var key in keys)
            {
                if (_currentKeyboard.IsKeyDown(key))
                    return true;
            }
        }

        if (GamePadBindings.TryGetValue(action, out var buttons))
        {
            foreach (var button in buttons)
            {
                if (_currentGamePad.IsButtonDown(button))
                    return true;
            }
        }

        return false;
    }

    public bool IsActionPressed(GameAction action)
    {
        if (KeyboardBindings.TryGetValue(action, out var keys))
        {
            foreach (var key in keys)
            {
                if (_currentKeyboard.IsKeyDown(key) && !_previousKeyboard.IsKeyDown(key))
                    return true;
            }
        }

        if (GamePadBindings.TryGetValue(action, out var buttons))
        {
            foreach (var button in buttons)
            {
                if (_currentGamePad.IsButtonDown(button) && !_previousGamePad.IsButtonDown(button))
                    return true;
            }
        }

        return false;
    }

    public bool IsActionReleased(GameAction action)
    {
        if (KeyboardBindings.TryGetValue(action, out var keys))
        {
            foreach (var key in keys)
            {
                if (!_currentKeyboard.IsKeyDown(key) && _previousKeyboard.IsKeyDown(key))
                    return true;
            }
        }

        if (GamePadBindings.TryGetValue(action, out var buttons))
        {
            foreach (var button in buttons)
            {
                if (!_currentGamePad.IsButtonDown(button) && _previousGamePad.IsButtonDown(button))
                    return true;
            }
        }

        return false;
    }
}
