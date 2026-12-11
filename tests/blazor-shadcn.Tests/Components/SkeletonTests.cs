using BlazorShadcn.Components;

namespace BlazorShadcn.Tests.Components;

/// <summary>
/// Component tests for <see cref="Skeleton"/> and <see cref="SkeletonText"/>, rendered with bUnit.
/// </summary>
public sealed class SkeletonTests : TestContext
{
    [Fact]
    public void Render_Skeleton_IsAriaHidden()
    {
        var cut = RenderComponent<Skeleton>(_ => { });

        Assert.Equal("true", cut.Find("div").GetAttribute("aria-hidden"));
    }

    [Fact]
    public void Render_Skeleton_HasBaseClasses()
    {
        var cut = RenderComponent<Skeleton>(_ => { });

        var classes = cut.Find("div").ClassList;
        Assert.Contains("animate-pulse", classes);
        Assert.Contains("rounded-md", classes);
    }

    [Fact]
    public void Render_SkeletonClassRoundedFull_ReplacesRoundedMd()
    {
        var cut = RenderComponent<Skeleton>(p => p.Add(s => s.Class, "h-12 w-12 rounded-full"));

        var classes = cut.Find("div").ClassList;
        Assert.Contains("h-12", classes);
        Assert.Contains("w-12", classes);
        Assert.Contains("rounded-full", classes);
        Assert.DoesNotContain("rounded-md", classes);
    }

    [Fact]
    public void Render_SkeletonText_DefaultsToThreeLines()
    {
        var cut = RenderComponent<SkeletonText>(_ => { });

        Assert.Equal(3, cut.FindAll("div[aria-hidden='true']").Count);
    }

    [Fact]
    public void Render_SkeletonTextLines5_RendersFiveLines()
    {
        var cut = RenderComponent<SkeletonText>(p => p.Add(s => s.Lines, 5));

        Assert.Equal(5, cut.FindAll("div[aria-hidden='true']").Count);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void Render_SkeletonTextLinesBelowOne_RendersExactlyOneLine(int lines)
    {
        var cut = RenderComponent<SkeletonText>(p => p.Add(s => s.Lines, lines));

        Assert.Single(cut.FindAll("div[aria-hidden='true']"));
    }

    [Fact]
    public void Render_SkeletonText_OnlyLastLineIsNarrowed()
    {
        var cut = RenderComponent<SkeletonText>(p => p.Add(s => s.Lines, 3));

        var lines = cut.FindAll("div[aria-hidden='true']");
        Assert.DoesNotContain("w-3/4", lines[0].ClassList);
        Assert.DoesNotContain("w-3/4", lines[1].ClassList);
        Assert.Contains("w-3/4", lines[2].ClassList);
    }

    [Fact]
    public void Render_SkeletonTextCustomLineClass_LastLineUsesW34NotWFull()
    {
        var cut = RenderComponent<SkeletonText>(p => p
            .Add(s => s.Lines, 3)
            .Add(s => s.LineClass, "h-3 w-full"));

        var lines = cut.FindAll("div[aria-hidden='true']");
        Assert.Contains("w-full", lines[0].ClassList);
        Assert.Contains("w-full", lines[1].ClassList);
        Assert.DoesNotContain("w-full", lines[2].ClassList);
        Assert.Contains("w-3/4", lines[2].ClassList);
    }

    [Fact]
    public void Render_SkeletonTextSingleLine_ThatLineIsNarrowed()
    {
        var cut = RenderComponent<SkeletonText>(p => p.Add(s => s.Lines, 1));

        var line = Assert.Single(cut.FindAll("div[aria-hidden='true']"));
        Assert.Contains("w-3/4", line.ClassList);
    }

    [Fact]
    public void Render_SkeletonTextClass_GoesToWrapperNotLines()
    {
        var cut = RenderComponent<SkeletonText>(p => p.Add(s => s.Class, "gap-4"));

        var wrapper = cut.Find("div");
        Assert.Contains("gap-4", wrapper.ClassList);
        Assert.DoesNotContain("gap-2", wrapper.ClassList);
        Assert.All(cut.FindAll("div[aria-hidden='true']"), line => Assert.DoesNotContain("gap-4", line.ClassList));
    }
}
