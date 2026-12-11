using BlazorShadcn.Theming;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace BlazorShadcn.Tests.Theming;

/// <summary>
/// Tests for <see cref="ThemeScript"/>: the generated bootstrap script text and its rendering through bUnit.
/// </summary>
public sealed class ThemeScriptTests : TestContext
{
    [Fact]
    public void BuildScript_ConfiguredKeyAndClass_EmitsJsonStringLiterals()
    {
        var script = ThemeScript.BuildScript(new ThemeOptions { StorageKey = "custom-key", DarkClass = "theme-dark" });

        Assert.Contains("localStorage.getItem(\"custom-key\")", script);
        Assert.Contains("root.classList.toggle(\"theme-dark\", dark)", script);
    }

    [Fact]
    public void BuildScript_HostileStorageKey_DoesNotEmitScriptClosingTagVerbatim()
    {
        var script = ThemeScript.BuildScript(new ThemeOptions { StorageKey = "</script><script>alert(1)\u2028\u2029" });

        Assert.DoesNotContain("</script>", script, StringComparison.Ordinal);
        Assert.DoesNotContain("<script>", script, StringComparison.Ordinal);
        Assert.DoesNotContain("\u2028", script, StringComparison.Ordinal);
        Assert.DoesNotContain("\u2029", script, StringComparison.Ordinal);
        Assert.Contains("\\u003C/script\\u003E\\u003Cscript\\u003Ealert(1)\\u2028\\u2029", script, StringComparison.Ordinal);
    }

    [Fact]
    public void BuildScript_DefaultModeDark_ReflectsDarkFallback()
    {
        var script = ThemeScript.BuildScript(new ThemeOptions { DefaultMode = ThemeMode.Dark });

        Assert.Contains("var fallback = \"dark\";", script);
    }

    [Theory]
    [InlineData(true, "if (true)")]
    [InlineData(false, "if (false)")]
    public void BuildScript_UseColorSchemeAttribute_SetsFlagLiteral(bool enabled, string expected)
    {
        var script = ThemeScript.BuildScript(new ThemeOptions { UseColorSchemeAttribute = enabled });

        Assert.Contains(expected, script);
    }

    [Fact]
    public void Render_WithNonce_RendersNonceAttribute()
    {
        Services.AddSingleton<IOptions<ThemeOptions>>(Options.Create(new ThemeOptions()));

        var cut = RenderComponent<ThemeScript>(p => p.Add(c => c.Nonce, "r4nd0m-nonce"));

        Assert.Equal("r4nd0m-nonce", cut.Find("script").GetAttribute("nonce"));
    }

    [Fact]
    public void Render_DefaultOptions_RendersExactlyOneScriptWithoutNonce()
    {
        Services.AddSingleton<IOptions<ThemeOptions>>(Options.Create(new ThemeOptions()));

        var cut = RenderComponent<ThemeScript>();

        var scripts = cut.FindAll("script");
        Assert.Single(scripts);
        Assert.False(scripts[0].HasAttribute("nonce"));
        Assert.Contains("localStorage.getItem(\"blazor-shadcn-theme\")", scripts[0].TextContent);
    }
}
