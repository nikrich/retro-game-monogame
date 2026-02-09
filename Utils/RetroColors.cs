using Microsoft.Xna.Framework;

namespace RetroGame.Utils;

public static class RetroColors
{
    // NES-inspired limited color palette
    public static readonly Color Black = new(0, 0, 0);
    public static readonly Color DarkGray = new(85, 85, 85);
    public static readonly Color LightGray = new(170, 170, 170);
    public static readonly Color White = new(255, 255, 255);

    public static readonly Color DarkRed = new(170, 0, 0);
    public static readonly Color Red = new(255, 85, 85);
    public static readonly Color DarkGreen = new(0, 170, 0);
    public static readonly Color Green = new(85, 255, 85);
    public static readonly Color DarkBlue = new(0, 0, 170);
    public static readonly Color Blue = new(85, 85, 255);

    public static readonly Color DarkCyan = new(0, 170, 170);
    public static readonly Color Cyan = new(85, 255, 255);
    public static readonly Color DarkYellow = new(170, 170, 0);
    public static readonly Color Yellow = new(255, 255, 85);
    public static readonly Color DarkMagenta = new(170, 0, 170);
    public static readonly Color Magenta = new(255, 85, 255);

    public static readonly Color Orange = new(255, 170, 0);
    public static readonly Color Brown = new(170, 85, 0);
    public static readonly Color Peach = new(255, 170, 85);
    public static readonly Color Navy = new(0, 0, 85);

    public static readonly Color Background = new(12, 12, 24);
    public static readonly Color HudText = White;
    public static readonly Color MenuHighlight = Yellow;
}
