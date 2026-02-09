using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RetroGame;

public class RetroRenderer
{
    public const int InternalWidth = 320;
    public const int InternalHeight = 180;

    private readonly GraphicsDevice _graphicsDevice;
    private readonly RenderTarget2D _renderTarget;

    public RenderTarget2D RenderTarget => _renderTarget;

    public RetroRenderer(GraphicsDevice graphicsDevice)
    {
        _graphicsDevice = graphicsDevice;
        _renderTarget = new RenderTarget2D(
            graphicsDevice,
            InternalWidth,
            InternalHeight,
            false,
            SurfaceFormat.Color,
            DepthFormat.None,
            0,
            RenderTargetUsage.DiscardContents);
    }

    public void BeginDraw()
    {
        _graphicsDevice.SetRenderTarget(_renderTarget);
        _graphicsDevice.Clear(Color.Black);
    }

    public void EndDraw(SpriteBatch spriteBatch)
    {
        _graphicsDevice.SetRenderTarget(null);
        _graphicsDevice.Clear(Color.Black);

        var (destRect, _) = CalculateScaledDestination();

        spriteBatch.Begin(
            samplerState: SamplerState.PointClamp,
            blendState: BlendState.Opaque);
        spriteBatch.Draw(_renderTarget, destRect, Color.White);
        spriteBatch.End();
    }

    public (Rectangle destination, int scale) CalculateScaledDestination()
    {
        var viewport = _graphicsDevice.Viewport;
        var scaleX = viewport.Width / InternalWidth;
        var scaleY = viewport.Height / InternalHeight;
        var scale = Math.Max(1, Math.Min(scaleX, scaleY));

        var scaledWidth = InternalWidth * scale;
        var scaledHeight = InternalHeight * scale;
        var x = (viewport.Width - scaledWidth) / 2;
        var y = (viewport.Height - scaledHeight) / 2;

        return (new Rectangle(x, y, scaledWidth, scaledHeight), scale);
    }

    public static void ConfigureGraphics(GraphicsDeviceManager graphics)
    {
        const int defaultScale = 4;
        graphics.PreferredBackBufferWidth = InternalWidth * defaultScale;
        graphics.PreferredBackBufferHeight = InternalHeight * defaultScale;
        graphics.SynchronizeWithVerticalRetrace = true;
        graphics.ApplyChanges();
    }
}
