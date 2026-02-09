using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RetroGame.Utils;

public class RetroRenderer
{
    public const int InternalWidth = 320;
    public const int InternalHeight = 180;

    private readonly GraphicsDeviceManager _graphics;
    private readonly GraphicsDevice _graphicsDevice;
    private RenderTarget2D _renderTarget;

    public RenderTarget2D RenderTarget => _renderTarget;

    public RetroRenderer(GraphicsDeviceManager graphics, GraphicsDevice graphicsDevice)
    {
        _graphics = graphics;
        _graphicsDevice = graphicsDevice;
        _renderTarget = new RenderTarget2D(graphicsDevice, InternalWidth, InternalHeight);

        ApplyWindowSize();
    }

    private void ApplyWindowSize()
    {
        // Start with 4x scale (1280x720)
        _graphics.PreferredBackBufferWidth = InternalWidth * 4;
        _graphics.PreferredBackBufferHeight = InternalHeight * 4;
        _graphics.ApplyChanges();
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

        var viewport = _graphicsDevice.Viewport;
        int scale = Math.Min(viewport.Width / InternalWidth, viewport.Height / InternalHeight);
        scale = Math.Max(scale, 1);

        int scaledWidth = InternalWidth * scale;
        int scaledHeight = InternalHeight * scale;
        int offsetX = (viewport.Width - scaledWidth) / 2;
        int offsetY = (viewport.Height - scaledHeight) / 2;

        var destRect = new Rectangle(offsetX, offsetY, scaledWidth, scaledHeight);

        spriteBatch.Begin(
            samplerState: SamplerState.PointClamp,
            blendState: BlendState.Opaque
        );
        spriteBatch.Draw(_renderTarget, destRect, Color.White);
        spriteBatch.End();
    }
}
