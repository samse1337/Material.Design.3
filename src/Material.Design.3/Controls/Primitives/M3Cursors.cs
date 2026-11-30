using Avalonia;
using Avalonia.Input;

namespace MaterialDesign3.Controls;

internal static class M3Cursors
{
    private static Cursor? _hand;
    private static Cursor? _sizeNs;
    private static Cursor? _default;

    public static Cursor? Hand => Application.Current is null ? null : (_hand ??= TryCreate(StandardCursorType.Hand));
    public static Cursor? SizeNorthSouth => Application.Current is null ? null : (_sizeNs ??= TryCreate(StandardCursorType.SizeNorthSouth));
    public static Cursor? Default => Application.Current is null ? null : (_default ??= TryGetDefault());

    private static Cursor? TryCreate(StandardCursorType kind)
    {
        try
        {
            return new Cursor(kind);
        }
        catch
        {
            return null;
        }
    }

    private static Cursor? TryGetDefault()
    {
        try
        {
            return Cursor.Default;
        }
        catch
        {
            return null;
        }
    }
}
