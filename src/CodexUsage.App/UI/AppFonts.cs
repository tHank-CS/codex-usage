using System.Drawing.Text;

namespace CodexUsage.App.UI;

/// <summary>
/// One place for the UI typeface and for how text is rasterized. Glyphs are drawn unhinted with
/// grayscale antialiasing, so fractional display scales keep even spacing and stroke weights.
/// </summary>
internal static class AppFonts
{
    private static readonly string[] PreferredFamilies =
    [
        "HarmonyOS Sans SC",
        "Segoe UI Variable Text",
        "Microsoft YaHei UI",
        "Segoe UI",
    ];

    public static string FamilyName { get; } = ResolveFamilyName();

    /// <summary>For control fonts, which WinForms rescales when the monitor DPI changes.</summary>
    public static Font Create(float sizeInPoints, FontStyle style = FontStyle.Regular)
        => new(FamilyName, sizeInPoints, style);

    /// <summary>For custom painting, where the size must follow the control's own monitor.</summary>
    public static Font CreateForDpi(float sizeInPoints, FontStyle style, int deviceDpi)
        => new(FamilyName, sizeInPoints * deviceDpi / 72f, style, GraphicsUnit.Pixel);

    public static void UseSmoothText(Graphics graphics)
        => graphics.TextRenderingHint = TextRenderingHint.AntiAlias;

    /// <summary>A format without GDI+'s built-in side padding, so text edges align exactly.</summary>
    public static StringFormat CreateFormat(
        StringAlignment horizontal = StringAlignment.Near,
        StringAlignment vertical = StringAlignment.Near)
    {
        var format = new StringFormat(StringFormat.GenericTypographic)
        {
            Alignment = horizontal,
            LineAlignment = vertical,
            Trimming = StringTrimming.EllipsisCharacter,
        };
        format.FormatFlags &= ~StringFormatFlags.LineLimit;
        return format;
    }

    private static string ResolveFamilyName()
    {
        using var installed = new InstalledFontCollection();
        var names = installed.Families
            .Select(family => family.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        return PreferredFamilies.FirstOrDefault(names.Contains) ?? FontFamily.GenericSansSerif.Name;
    }
}
