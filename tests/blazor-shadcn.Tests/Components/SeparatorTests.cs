using BlazorShadcn.Components;

namespace BlazorShadcn.Tests.Components;

/// <summary>
/// Component tests for <see cref="Separator"/>, rendered with bUnit.
/// </summary>
public sealed class SeparatorTests : TestContext
{
    [Fact]
    public void Render_Default_IsDecorativeWithoutAriaOrientation()
    {
        var cut = RenderComponent<Separator>(_ => { });

        var div = cut.Find("div");
        Assert.Equal("none", div.GetAttribute("role"));
        Assert.False(div.HasAttribute("aria-orientation"));
    }

    [Fact]
    public void Render_Default_HasHorizontalClasses()
    {
        var cut = RenderComponent<Separator>(_ => { });

        var classes = cut.Find("div").ClassList;
        Assert.Contains("h-[1px]", classes);
        Assert.Contains("w-full", classes);
    }

    [Fact]
    public void Render_NotDecorativeHorizontal_HasSeparatorRoleWithoutAriaOrientation()
    {
        var cut = RenderComponent<Separator>(p => p.Add(s => s.Decorative, false));

        var div = cut.Find("div");
        Assert.Equal("separator", div.GetAttribute("role"));
        Assert.False(div.HasAttribute("aria-orientation"));
    }

    [Fact]
    public void Render_NotDecorativeVertical_HasAriaOrientationVertical()
    {
        var cut = RenderComponent<Separator>(p => p
            .Add(s => s.Decorative, false)
            .Add(s => s.Orientation, SeparatorOrientation.Vertical));

        var div = cut.Find("div");
        Assert.Equal("separator", div.GetAttribute("role"));
        Assert.Equal("vertical", div.GetAttribute("aria-orientation"));
    }

    [Fact]
    public void Render_DecorativeVertical_HasNoAriaOrientation()
    {
        var cut = RenderComponent<Separator>(p => p
            .Add(s => s.Orientation, SeparatorOrientation.Vertical));

        var div = cut.Find("div");
        Assert.Equal("none", div.GetAttribute("role"));
        Assert.False(div.HasAttribute("aria-orientation"));
    }

    [Fact]
    public void Render_Vertical_HasVerticalClasses_AndNotHorizontalClasses()
    {
        var cut = RenderComponent<Separator>(p => p
            .Add(s => s.Orientation, SeparatorOrientation.Vertical));

        var classes = cut.Find("div").ClassList;
        Assert.Contains("h-full", classes);
        Assert.Contains("w-[1px]", classes);
        Assert.DoesNotContain("h-[1px]", classes);
        Assert.DoesNotContain("w-full", classes);
    }

    [Fact]
    public void Render_ClassParameter_ReplacesConflictingBackground()
    {
        var cut = RenderComponent<Separator>(p => p.Add(s => s.Class, "bg-red-500"));

        var classes = cut.Find("div").ClassList;
        Assert.Contains("bg-red-500", classes);
        Assert.DoesNotContain("bg-border", classes);
    }
}
