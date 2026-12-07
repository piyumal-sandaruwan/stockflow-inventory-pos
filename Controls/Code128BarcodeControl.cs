using System;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using ZXing;
using ZXing.Common;

namespace InventoryManager.Controls;

/// <summary>Renders a real Code 128 barcode in Avalonia without a platform-specific imaging package.</summary>
public sealed class Code128BarcodeControl : Control
{
    public static readonly StyledProperty<string> CodeProperty =
        AvaloniaProperty.Register<Code128BarcodeControl, string>(nameof(Code), string.Empty);

    private WriteableBitmap? _barcodeBitmap;

    public string Code
    {
        get => GetValue(CodeProperty);
        set => SetValue(CodeProperty, value);
    }

    static Code128BarcodeControl()
    {
        AffectsRender<Code128BarcodeControl>(CodeProperty);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == CodeProperty)
            Regenerate();
    }

    private void Regenerate()
    {
        _barcodeBitmap?.Dispose();
        _barcodeBitmap = null;

        if (string.IsNullOrWhiteSpace(Code))
        {
            InvalidateVisual();
            return;
        }

        var writer = new BarcodeWriterPixelData
        {
            Format = BarcodeFormat.CODE_128,
            Options = new EncodingOptions
            {
                Width = 560,
                Height = 150,
                Margin = 12,
                PureBarcode = true
            }
        };

        var pixels = writer.Write(Code);
        var bitmap = new WriteableBitmap(
            new PixelSize(pixels.Width, pixels.Height),
            new Vector(96, 96),
            PixelFormat.Bgra8888,
            AlphaFormat.Unpremul);

        using (var framebuffer = bitmap.Lock())
        {
            var sourceStride = pixels.Width * 4;
            for (var row = 0; row < pixels.Height; row++)
            {
                Marshal.Copy(
                    pixels.Pixels,
                    row * sourceStride,
                    IntPtr.Add(framebuffer.Address, row * framebuffer.RowBytes),
                    sourceStride);
            }
        }

        _barcodeBitmap = bitmap;
        InvalidateVisual();
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (_barcodeBitmap is null || Bounds.Width <= 0 || Bounds.Height <= 0)
            return;

        context.DrawImage(
            _barcodeBitmap,
            new Rect(0, 0, _barcodeBitmap.PixelSize.Width, _barcodeBitmap.PixelSize.Height),
            Bounds);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _barcodeBitmap?.Dispose();
        _barcodeBitmap = null;
        base.OnDetachedFromVisualTree(e);
    }
}
