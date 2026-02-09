using Microsoft.Xna.Framework;

namespace RetroGame;

/// <summary>
/// NES-inspired retro color palette.
/// </summary>
public static class RetroPalette
{
    // Blacks / Grays
    public static readonly Color Black = new(0, 0, 0);
    public static readonly Color DarkGray = new(85, 85, 85);
    public static readonly Color MidGray = new(170, 170, 170);
    public static readonly Color White = new(255, 255, 255);

    // Reds
    public static readonly Color DarkRed = new(136, 20, 0);
    public static readonly Color Red = new(228, 56, 56);
    public static readonly Color LightRed = new(255, 148, 148);

    // Blues
    public static readonly Color DarkBlue = new(32, 56, 180);
    public static readonly Color Blue = new(60, 100, 252);
    public static readonly Color LightBlue = new(148, 184, 255);

    // Greens
    public static readonly Color DarkGreen = new(0, 120, 0);
    public static readonly Color Green = new(76, 196, 76);
    public static readonly Color LightGreen = new(172, 252, 172);

    // Yellows / Oranges
    public static readonly Color Orange = new(228, 120, 20);
    public static readonly Color Yellow = new(252, 216, 60);
    public static readonly Color LightYellow = new(255, 252, 188);

    // Purples
    public static readonly Color DarkPurple = new(104, 36, 148);
    public static readonly Color Purple = new(168, 80, 212);
    public static readonly Color LightPurple = new(216, 168, 252);

    // Cyans
    public static readonly Color DarkCyan = new(0, 120, 136);
    public static readonly Color Cyan = new(60, 196, 212);
    public static readonly Color LightCyan = new(164, 244, 252);

    // Skin / Brown tones
    public static readonly Color Brown = new(120, 72, 20);
    public static readonly Color Tan = new(196, 148, 84);

    // Background colors
    public static readonly Color NightSky = new(12, 12, 36);
    public static readonly Color DeepSpace = new(4, 4, 16);
}
