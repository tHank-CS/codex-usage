namespace CodexUsage.App.UI;

internal sealed class SmoothLabel : Label
{
    protected override void OnPaint(PaintEventArgs eventArgs)
    {
        AppFonts.UseSmoothText(eventArgs.Graphics);
        var (horizontal, vertical) = Alignments(TextAlign);
        using var format = AppFonts.CreateFormat(horizontal, vertical);
        using var brush = new SolidBrush(ForeColor);
        eventArgs.Graphics.DrawString(Text, Font, brush, ClientRectangle, format);
    }

    private static (StringAlignment Horizontal, StringAlignment Vertical) Alignments(ContentAlignment alignment)
    {
        var horizontal = alignment switch
        {
            ContentAlignment.TopCenter or ContentAlignment.MiddleCenter or ContentAlignment.BottomCenter
                => StringAlignment.Center,
            ContentAlignment.TopRight or ContentAlignment.MiddleRight or ContentAlignment.BottomRight
                => StringAlignment.Far,
            _ => StringAlignment.Near,
        };
        var vertical = alignment switch
        {
            ContentAlignment.MiddleLeft or ContentAlignment.MiddleCenter or ContentAlignment.MiddleRight
                => StringAlignment.Center,
            ContentAlignment.BottomLeft or ContentAlignment.BottomCenter or ContentAlignment.BottomRight
                => StringAlignment.Far,
            _ => StringAlignment.Near,
        };
        return (horizontal, vertical);
    }
}

internal sealed class SmoothButton : Button
{
    private const int DisabledTextAlpha = 120;

    public SmoothButton()
    {
        UseCompatibleTextRendering = true;
    }

    protected override void OnPaint(PaintEventArgs eventArgs)
    {
        AppFonts.UseSmoothText(eventArgs.Graphics);
        if (Enabled)
        {
            base.OnPaint(eventArgs);
            return;
        }

        // The stock disabled style is dark gray, which disappears on the dark theme.
        using var background = new SolidBrush(BackColor);
        using var border = new Pen(FlatAppearance.BorderColor);
        using var foreground = new SolidBrush(Color.FromArgb(DisabledTextAlpha, ForeColor));
        using var format = AppFonts.CreateFormat(StringAlignment.Center, StringAlignment.Center);
        format.FormatFlags |= StringFormatFlags.NoWrap;
        eventArgs.Graphics.FillRectangle(background, ClientRectangle);
        eventArgs.Graphics.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
        eventArgs.Graphics.DrawString(Text, Font, foreground, ClientRectangle, format);
    }
}

internal sealed class SmoothCheckBox : CheckBox
{
    public SmoothCheckBox()
    {
        UseCompatibleTextRendering = true;
    }

    protected override void OnPaint(PaintEventArgs eventArgs)
    {
        AppFonts.UseSmoothText(eventArgs.Graphics);
        base.OnPaint(eventArgs);
    }
}

internal sealed class SmoothComboBox : ComboBox
{
    private const int LogicalItemHeight = 22;

    public SmoothComboBox()
    {
        DrawMode = DrawMode.OwnerDrawFixed;
        DropDownStyle = ComboBoxStyle.DropDownList;
        FlatStyle = FlatStyle.Flat;
    }

    protected override void OnHandleCreated(EventArgs eventArgs)
    {
        base.OnHandleCreated(eventArgs);
        ItemHeight = LogicalToDeviceUnits(LogicalItemHeight);
    }

    protected override void OnDpiChangedAfterParent(EventArgs eventArgs)
    {
        base.OnDpiChangedAfterParent(eventArgs);
        ItemHeight = LogicalToDeviceUnits(LogicalItemHeight);
    }

    protected override void OnDrawItem(DrawItemEventArgs eventArgs)
    {
        if (eventArgs.Index < 0)
        {
            return;
        }

        var highlighted = eventArgs.State.HasFlag(DrawItemState.Selected)
            && !eventArgs.State.HasFlag(DrawItemState.ComboBoxEdit);
        using var background = new SolidBrush(highlighted ? SystemColors.Highlight : BackColor);
        using var foreground = new SolidBrush(highlighted ? SystemColors.HighlightText : ForeColor);
        eventArgs.Graphics.FillRectangle(background, eventArgs.Bounds);

        var textBounds = eventArgs.Bounds;
        var inset = LogicalToDeviceUnits(4);
        textBounds.X += inset;
        textBounds.Width -= inset;
        AppFonts.UseSmoothText(eventArgs.Graphics);
        using var format = AppFonts.CreateFormat(vertical: StringAlignment.Center);
        eventArgs.Graphics.DrawString(GetItemText(Items[eventArgs.Index]), Font, foreground, textBounds, format);
    }
}

internal sealed class SmoothMenuRenderer : ToolStripProfessionalRenderer
{
    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs eventArgs)
    {
        if (eventArgs.TextFont is null)
        {
            base.OnRenderItemText(eventArgs);
            return;
        }

        AppFonts.UseSmoothText(eventArgs.Graphics);
        using var format = AppFonts.CreateFormat(vertical: StringAlignment.Center);
        format.FormatFlags |= StringFormatFlags.NoWrap;
        format.Trimming = StringTrimming.None;
        using var brush = new SolidBrush(eventArgs.Item.Enabled ? eventArgs.TextColor : SystemColors.GrayText);
        eventArgs.Graphics.DrawString(
            eventArgs.Text,
            eventArgs.TextFont,
            brush,
            eventArgs.TextRectangle,
            format);
    }
}
