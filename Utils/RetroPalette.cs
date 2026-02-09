using Microsoft.Xna.Framework;

namespace RetroGame.Utils;

public static class RetroPalette
{
    // NES-inspired color palette
    public static readonly Color Black = new(0, 0, 0);
    public static readonly Color DarkBlue = new(0, 0, 168);
    public static readonly Color DarkRed = new(168, 0, 0);
    public static readonly Color DarkPurple = new(168, 0, 168);
    public static readonly Color DarkGreen = new(0, 168, 0);
    public static readonly Color DarkCyan = new(0, 168, 168);
    public static readonly Color Brown = new(168, 84, 0);
    public static readonly Color LightGray = new(168, 168, 168);
    public static readonly Color DarkGray = new(84, 84, 84);
    public static readonly Color Blue = new(84, 84, 252);
    public static readonly Color Red = new(252, 84, 84);
    public static readonly Color Purple = new(252, 84, 252);
    public static readonly Color Green = new(84, 252, 84);
    public static readonly Color Cyan = new(84, 252, 252);
    public static readonly Color Yellow = new(252, 252, 84);
    public static readonly Color White = new(252, 252, 252);
    public static readonly Color Orange = new(252, 168, 0);
    public static readonly Color Peach = new(252, 168, 168);
    public static readonly Color Sky = new(60, 188, 252);
    public static readonly Color NavyBlue = new(0, 0, 108);

    public static readonly Color[] All =
    [
        Black, DarkBlue, DarkRed, DarkPurple,
        DarkGreen, DarkCyan, Brown, LightGray,
        DarkGray, Blue, Red, Purple,
        Green, Cyan, Yellow, White,
        Orange, Peach, Sky, NavyBlue
    ];

    public static readonly Color Background = NavyBlue;
    public static readonly Color HudText = White;
    public static readonly Color MenuHighlight = Yellow;
    public static readonly Color MenuText = LightGray;
}
