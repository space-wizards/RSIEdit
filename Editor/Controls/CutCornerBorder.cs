using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Editor.Controls;

/// <summary>
///     A border whose top right and bottom left corners are cut off, like the buttons in SS14.
/// </summary>
public class CutCornerBorder : Decorator
{
    private const double Cut = 4;

    public static readonly StyledProperty<IBrush?> BackgroundProperty =
        Border.BackgroundProperty.AddOwner<CutCornerBorder>();

    public static readonly StyledProperty<IBrush?> BorderBrushProperty =
        Border.BorderBrushProperty.AddOwner<CutCornerBorder>();

    static CutCornerBorder()
    {
        AffectsRender<CutCornerBorder>(BackgroundProperty, BorderBrushProperty);
    }

    public IBrush? Background
    {
        get => GetValue(BackgroundProperty);
        set => SetValue(BackgroundProperty, value);
    }

    public IBrush? BorderBrush
    {
        get => GetValue(BorderBrushProperty);
        set => SetValue(BorderBrushProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        var pen = BorderBrush == null ? null : new Pen(BorderBrush);
        var rect = new Rect(Bounds.Size).Deflate(pen == null ? 0 : 0.5);
        if (rect.Width <= Cut || rect.Height <= Cut)
            return;

        var geometry = new StreamGeometry();
        using (var path = geometry.Open())
        {
            path.BeginFigure(rect.TopLeft, true);
            path.LineTo(new Point(rect.Right - Cut, rect.Top));
            path.LineTo(new Point(rect.Right, rect.Top + Cut));
            path.LineTo(rect.BottomRight);
            path.LineTo(new Point(rect.Left + Cut, rect.Bottom));
            path.LineTo(new Point(rect.Left, rect.Bottom - Cut));
            path.EndFigure(true);
        }

        context.DrawGeometry(Background, pen, geometry);
    }
}
