using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RetroGame.Utils;

public class RetroRenderer
{
    public const int InternalWidth = 320;
    public const int InternalHeight = 180;

    private readonly GraphicsDeviceManager _graphics;
    private readonly GraphicsDevice _device;
    private RenderTarget2D _renderTarget;

    public RetroRenderer(GraphicsDeviceManager graphics, GraphicsDevice device)
    {
        _graphics = graphics;
        _device = device;
        _renderTarget = new RenderTarget2D(device, InternalWidth, InternalHeight);

        _graphics.PreferredBackBufferWidth = InternalWidth * 4;
        _graphics.PreferredBackBufferHeight = InternalHeight * 4;
        _graphics.ApplyChanges();
    }

    public void BeginDraw()
    {
        _device.SetRenderTarget(_renderTarget);
        _device.Clear(Color.Black);
    }

    public void EndDraw(SpriteBatch spriteBatch)
    {
        _device.SetRenderTarget(null);
        _device.Clear(Color.Black);

        var (destRect, scale) = CalculateScaling();

        spriteBatch.Begin(
            samplerState: SamplerState.PointClamp,
            blendState: BlendState.AlphaBlend);
        spriteBatch.Draw(_renderTarget, destRect, Color.White);
        spriteBatch.End();
    }

    private (Rectangle destRect, int scale) CalculateScaling()
    {
        var backBufferWidth = _device.PresentationParameters.BackBufferWidth;
        var backBufferHeight = _device.PresentationParameters.BackBufferHeight;

        var scaleX = backBufferWidth / InternalWidth;
        var scaleY = backBufferHeight / InternalHeight;
        var scale = Math.Max(1, Math.Min(scaleX, scaleY));

        var scaledWidth = InternalWidth * scale;
        var scaledHeight = InternalHeight * scale;
        var offsetX = (backBufferWidth - scaledWidth) / 2;
        var offsetY = (backBufferHeight - scaledHeight) / 2;

        return (new Rectangle(offsetX, offsetY, scaledWidth, scaledHeight), scale);
    }
}
