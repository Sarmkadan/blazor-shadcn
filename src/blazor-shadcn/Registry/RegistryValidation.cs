using System.Text.RegularExpressions;

namespace BlazorShadcn.Registry;

/// <summary>Argument checks shared by <see cref="RegistryEntry"/> and <see cref="ComponentRegistry"/>.</summary>
internal static partial class RegistryValidation
{
    [GeneratedRegex(@"^[a-z][a-z0-9]*(-[a-z0-9]+)*\z", RegexOptions.CultureInvariant)]
    private static partial Regex KebabCaseRegex();

    /// <summary>Returns <see langword="true"/> when <paramref name="name"/> is lowercase kebab-case, e.g. <c>"dropdown-menu"</c>.</summary>
    public static bool IsKebabCase(string name) => KebabCaseRegex().IsMatch(name);

    /// <summary>
    /// Returns <see langword="true"/> when <paramref name="path"/> is a relative path made only of
    /// <c>/</c>-separated segments that cannot escape the registry root. The check is per segment and does
    /// not depend on the host OS, so a path accepted on CI is also safe on Windows.
    /// </summary>
    /// <remarks>
    /// Rejects: empty input; empty, <c>.</c> or <c>..</c> segments (so no leading, trailing or doubled <c>/</c>);
    /// backslashes; <c>:</c> anywhere (drive letters, streams); characters below U+0020 (including NUL);
    /// a segment starting with <c>~</c> (shell home expansion); and a segment with leading or trailing
    /// whitespace or a trailing <c>.</c>. A <c>..</c> inside a longer name (<c>Foo..Bar.razor</c>) is allowed.
    /// </remarks>
    public static bool IsSafeRelativePath(string? path)
    {
        if (string.IsNullOrEmpty(path) || path.Contains('\\') || path.Contains(':'))
        {
            return false;
        }

        foreach (var c in path)
        {
            if (c < 0x20)
            {
                return false;
            }
        }

        foreach (var segment in path.Split('/'))
        {
            if (segment.Length == 0
                || segment == "."
                || segment == ".."
                || segment[0] == '~'
                || char.IsWhiteSpace(segment[0])
                || char.IsWhiteSpace(segment[^1])
                || segment[^1] == '.')
            {
                return false;
            }
        }

        return true;
    }
}
