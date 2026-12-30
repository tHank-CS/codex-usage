using System.Drawing.Drawing2D;
using CodexUsage.Models;

namespace CodexUsage.App.UI;

public sealed class UsageMeterControl : Control
{
    private const float LogicalDpi = 96f;

    private ThemePalette _palette = ThemePalette.Resolve(Settings.ThemeMode.System);
    private string _title = "Usage";
    private string _detail = "Waiting for Codex";
    private double? _availablePercent;
    private bool _unlimited;

    public UsageMeterControl()
    {
        DoubleBuffered = true;
        Height = 78;
        SetStyle(ControlStyles.ResizeRedraw, true);
    }

    public void SetData(string title, RateLimitWindow? window, string detail, ThemePalette palette)
    {
        _title = title;
        _detail = detail;
        _availablePercent = window?.AvailablePercent;
        _unlimited = false;
        _palette = palette;
        Invalidate();
    }

    public void SetLoading(string title, ThemePalette palette)
    {
        _title = title;
        _detail = "Loading usage…";
        _availablePercent = null;
        _unlimited = false;
        _palette = palette;
        Invalidate();
    }

    public void SetUnlimited(string title, string detail, ThemePalette palette)
    {
        _title = title;
        _detail = detail;
        _availablePercent = 100;
        _unlimited = true;
        _palette = palette;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        AppFonts.UseSmoothText(graphics);
        var scale = DeviceDpi / LogicalDpi;

        using var background = new SolidBrush(_palette.Card);
        using var path = RoundedRectangle(ClientRectangle, 10f * scale);
        graphics.FillPath(background, path);
        using var border = new Pen(_palette.Border, Math.Max(1f, scale));
        graphics.DrawPath(border, path);

        var innerLeft = 14f * scale;
        using var titleFont = AppFonts.CreateForDpi(9.25f, FontStyle.Bold, DeviceDpi);
        using var percentFont = AppFonts.CreateForDpi(12.5f, FontStyle.Bold, DeviceDpi);
        using var detailFont = AppFonts.CreateForDpi(8.25f, FontStyle.Regular, DeviceDpi);
        using var textBrush = new SolidBrush(_palette.Text);
        using var secondaryBrush = new SolidBrush(_palette.SecondaryText);

        using var leftFormat = AppFonts.CreateFormat();
        using var rightFormat = AppFonts.CreateFormat(StringAlignment.Far);
        leftFormat.FormatFlags |= StringFormatFlags.NoWrap;
        rightFormat.FormatFlags |= StringFormatFlags.NoWrap;
        var innerRight = Width - innerLeft;

        var percentText = _unlimited
            ? "available"
            : _availablePercent is null ? "—" : $"{_availablePercent:0.#}% available";
        var percentWidth = graphics.MeasureString(percentText, percentFont, PointF.Empty, rightFormat).Width;
        graphics.DrawString(
            percentText,
            percentFont,
            textBrush,
            new RectangleF(innerLeft, 8f * scale, innerRight - innerLeft, percentFont.GetHeight(graphics)),
            rightFormat);
        if (_unlimited)
        {
            percentWidth += 5f * scale;
            percentWidth += DrawInfinity(graphics, percentFont, textBrush, innerRight - percentWidth, 8f * scale);
        }

        graphics.DrawString(
            _title,
            titleFont,
            textBrush,
            new RectangleF(
                innerLeft,
                11f * scale,
                Math.Max(0f, innerRight - innerLeft - percentWidth - (8f * scale)),
                titleFont.GetHeight(graphics)),
            leftFormat);
        graphics.DrawString(
            _detail,
            detailFont,
            secondaryBrush,
            new RectangleF(innerLeft, 34f * scale, innerRight - innerLeft, detailFont.GetHeight(graphics)),
            leftFormat);

        var trackRectangle = new RectangleF(
            innerLeft,
            Height - (14f * scale),
            Width - (innerLeft * 2),
            5f * scale);
        using var trackPath = RoundedRectangle(trackRectangle, 3f * scale);
        using var trackBrush = new SolidBrush(_palette.Border);
        graphics.FillPath(trackBrush, trackPath);

        if (_unlimited)
        {
            DrawUnlimitedBar(graphics, trackRectangle, scale);
        }
        else if (_availablePercent is > 0)
        {
            var width = Math.Max(
                5f * scale,
                trackRectangle.Width * (float)(_availablePercent.Value / 100d));
            var fillRectangle = new RectangleF(trackRectangle.X, trackRectangle.Y, width, trackRectangle.Height);
            using var fillPath = RoundedRectangle(fillRectangle, 3f * scale);
            using var fillBrush = new SolidBrush(_palette.AvailabilityColor(_availablePercent.Value));
            graphics.FillPath(fillBrush, fillPath);
        }
    }

    /// <summary>
    /// Draws the sign at digit height and centered on the digits of <paramref name="font"/>, because
    /// typefaces draw it much smaller and place it differently. Returns the width it occupies.
    /// </summary>
    private static float DrawInfinity(Graphics graphics, Font font, Brush brush, float right, float textTop)
    {
        const float sizeRelativeToText = 1.76f;
        const float digitHeight = 0.7f;
        var family = font.FontFamily;
        var ascent = font.Size * family.GetCellAscent(font.Style) / family.GetEmHeight(font.Style);
        var centerY = textTop + ascent - (font.Size * digitHeight / 2f);

        using var path = new GraphicsPath();
        path.AddString(
            "∞",
            family,
            (int)font.Style,
            font.Size * sizeRelativeToText,
            PointF.Empty,
            StringFormat.GenericTypographic);
        var bounds = path.GetBounds();
        using var placement = new Matrix();
        placement.Translate(right - bounds.Right, centerY - (bounds.Top + (bounds.Height / 2f)));
        path.Transform(placement);
        graphics.FillPath(brush, path);
        return bounds.Width;
    }

    private void DrawUnlimitedBar(Graphics graphics, RectangleF bar, float scale)
    {
        var colors = _palette.UnlimitedGradient;
        var positions = colors.Select((_, index) => index / (float)(colors.Length - 1)).ToArray();
        var brushBounds = RectangleF.Inflate(bar, 6f * scale, 6f * scale);

        // Stacked translucent outlines read as a soft neon glow around the solid bar.
        const int glowLayers = 4;
        for (var layer = glowLayers; layer >= 0; layer--)
        {
            var spread = layer * 1.1f * scale;
            var alpha = layer == 0 ? 255 : _palette.IsDark ? 30 : 18;
            using var brush = new LinearGradientBrush(brushBounds, colors[0], colors[^1], LinearGradientMode.Horizontal)
            {
                InterpolationColors = new ColorBlend
                {
                    Colors = colors.Select(color => Color.FromArgb(alpha, color)).ToArray(),
                    Positions = positions,
                },
            };
            using var path = RoundedRectangle(RectangleF.Inflate(bar, spread, spread), (2.5f * scale) + spread);
            graphics.FillPath(brush, path);
        }
    }

    private static GraphicsPath RoundedRectangle(Rectangle rectangle, float radius)
        => RoundedRectangle(new RectangleF(rectangle.X, rectangle.Y, rectangle.Width - 1, rectangle.Height - 1), radius);

    private static GraphicsPath RoundedRectangle(RectangleF rectangle, float radius)
    {
        var diameter = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(rectangle.X, rectangle.Y, diameter, diameter, 180, 90);
        path.AddArc(rectangle.Right - diameter, rectangle.Y, diameter, diameter, 270, 90);
        path.AddArc(rectangle.Right - diameter, rectangle.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(rectangle.X, rectangle.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
