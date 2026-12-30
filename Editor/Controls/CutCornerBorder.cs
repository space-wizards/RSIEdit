using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Editor.Controls;

/// <summary>
///     A border with its top right and bottom left corners cut off, like the buttons in Space Station 14.
///     The outline follows the cuts.
/// </summary>
public class CutCornerBorder : Decorator
{
    public static readonly StyledProperty<IBrush?> BackgroundProperty =
        Border.BackgroundProperty.AddOwner<CutCornerBorder>();

    public static readonly StyledProperty<IBrush?> BorderBrushProperty =
        Border.BorderBrushProperty.AddOwner<CutCornerBorder>();

    public static readonly StyledProperty<double> OutlineProperty =
        AvaloniaProperty.Register<CutCornerBorder, double>(nameof(Outline), 1);

    public static readonly StyledProperty<double> CutProperty =
        AvaloniaProperty.Register<CutCornerBorder, double>(nameof(Cut), 4);

    static CutCornerBorder()
    {
        AffectsRender<CutCornerBorder>(BackgroundProperty, BorderBrushProperty, OutlineProperty, CutProperty);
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

    /// <summary>
    ///     How thick the outline is.
    /// </summary>
    public double Outline
    {
        get => GetValue(OutlineProperty);
        set => SetValue(OutlineProperty, value);
    }

    public double Cut
    {
        get => GetValue(CutProperty);
        set => SetValue(CutProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        var pen = BorderBrush == null || Outline <= 0 ? null : new Pen(BorderBrush, Outline);
        var rect = new Rect(Bounds.Size).Deflate(pen == null ? 0 : Outline / 2);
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
