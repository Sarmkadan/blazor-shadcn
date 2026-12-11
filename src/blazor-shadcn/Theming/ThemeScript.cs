using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.Options;

namespace BlazorShadcn.Theming;

/// <summary>
/// Renders an inline, synchronous <c>&lt;script&gt;</c> that applies the stored color scheme before the first paint,
/// so a user who chose dark does not see a light flash on load. Place it in <c>&lt;head&gt;</c> of <c>App.razor</c>,
/// outside the interactive routes component. It works with static server rendering and needs no interactivity.
/// </summary>
/// <remarks>
/// The script reads the same <c>localStorage</c> key, fallback mode, dark class and <c>data-theme</c> setting as
/// <see cref="ThemeService"/> and <c>theme.js</c>, all taken from <see cref="ThemeOptions"/>. Every value is embedded
/// as a JSON string literal with <c>&lt;</c>, <c>&gt;</c>, <c>&amp;</c> and U+2028/U+2029 escaped, so configuration
/// values cannot end the script element.
/// </remarks>
public sealed class ThemeScript : ComponentBase
{
    private readonly ThemeOptions _options;

    /// <summary>Creates the script component from the registered <see cref="ThemeOptions"/>.</summary>
    /// <param name="options">The theme options; their values are read when the component renders.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is <see langword="null"/>.</exception>
    public ThemeScript(IOptions<ThemeOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _options = options.Value;
    }

    /// <summary>
    /// The CSP nonce written to the script's <c>nonce</c> attribute. Leave <see langword="null"/> or empty when the
    /// site does not use a nonce-based Content-Security-Policy; the attribute is then omitted.
    /// </summary>
    [Parameter]
    public string? Nonce { get; set; }

    /// <inheritdoc />
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, "script");
        if (!string.IsNullOrEmpty(Nonce))
        {
            builder.AddAttribute(1, "nonce", Nonce);
        }

        // Raw markup, not text: the script body is JavaScript and must not be HTML-encoded. The literals built by
        // BuildScript are escaped for a script context, so the content cannot close the element.
        builder.AddMarkupContent(2, BuildScript(_options));
        builder.CloseElement();
    }

    /// <summary>
    /// Builds the JavaScript source of the bootstrap script for <paramref name="options"/>. Empty or invalid values
    /// fall back to the same defaults as <c>theme.js</c>: the default storage key, the <c>dark</c> class and
    /// <see cref="ThemeMode.System"/>.
    /// </summary>
    /// <param name="options">The theme options to embed.</param>
    /// <returns>The script body, without the enclosing <c>&lt;script&gt;</c> tag.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is <see langword="null"/>.</exception>
    public static string BuildScript(ThemeOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var storageKey = string.IsNullOrEmpty(options.StorageKey) ? ThemeService.DefaultStorageKey : options.StorageKey;
        var darkClass = string.IsNullOrEmpty(options.DarkClass) ? "dark" : options.DarkClass;

        var storageKeyLiteral = ToJsLiteral(storageKey);
        var darkClassLiteral = ToJsLiteral(darkClass);
        var fallbackLiteral = ToJsLiteral(ToJsMode(options.DefaultMode));
        var attributeEnabled = options.UseColorSchemeAttribute ? "true" : "false";

        return $$"""
            (function () {
              try {
                var fallback = {{fallbackLiteral}};
                var stored = null;
                try {
                  stored = localStorage.getItem({{storageKeyLiteral}});
                } catch (e) {
                  // Storage can be unavailable (privacy modes, sandboxed frames); use the configured default.
                }
                var mode = stored === "light" || stored === "dark" || stored === "system" ? stored : fallback;
                var dark = mode === "dark" || (mode === "system" && window.matchMedia("(prefers-color-scheme: dark)").matches);
                var root = document.documentElement;
                root.classList.toggle({{darkClassLiteral}}, dark);
                if ({{attributeEnabled}}) {
                  root.setAttribute("data-theme", dark ? "dark" : "light");
                }
              } catch (e) {
                // Never let the theme bootstrap break the page.
              }
            })();
            """;
    }

    private static string ToJsLiteral(string value) => JsonSerializer.Serialize(value);

    private static string ToJsMode(ThemeMode mode) => mode switch
    {
        ThemeMode.Light => "light",
        ThemeMode.Dark => "dark",
        _ => "system",
    };
}
