using BlazorShadcn.Components;
using Microsoft.AspNetCore.Components;

namespace BlazorShadcn.Tests.Components;

/// <summary>
/// Component tests for the Card family (<see cref="Card"/>, <see cref="CardHeader"/>, <see cref="CardTitle"/>,
/// <see cref="CardDescription"/>, <see cref="CardContent"/>, <see cref="CardFooter"/>), rendered with bUnit.
/// </summary>
public sealed class CardTests : TestContext
{
    [Fact]
    public void Render_Card_IsDivWithBaseClasses()
    {
        var cut = RenderComponent<Card>(_ => { });

        var root = cut.Find("div");
        Assert.Contains("rounded-xl", root.ClassList);
        Assert.Contains("border", root.ClassList);
        Assert.Contains("bg-card", root.ClassList);
        Assert.Contains("text-card-foreground", root.ClassList);
        Assert.Contains("shadow", root.ClassList);
    }

    [Fact]
    public void Render_CardHeader_IsDivWithBaseClasses()
    {
        var cut = RenderComponent<CardHeader>(_ => { });

        var root = cut.Find("div");
        Assert.Contains("flex", root.ClassList);
        Assert.Contains("flex-col", root.ClassList);
        Assert.Contains("space-y-1.5", root.ClassList);
        Assert.Contains("p-6", root.ClassList);
    }

    [Fact]
    public void Render_CardTitle_DefaultsToH3WithBaseClasses()
    {
        var cut = RenderComponent<CardTitle>(p => p.AddChildContent("Title"));

        var title = cut.Find("h3");
        Assert.Equal("Title", title.TextContent);
        Assert.Contains("font-semibold", title.ClassList);
        Assert.Contains("leading-none", title.ClassList);
        Assert.Contains("tracking-tight", title.ClassList);
    }

    [Fact]
    public void Render_CardTitleAsH2_RendersH2()
    {
        var cut = RenderComponent<CardTitle>(p => p
            .Add(t => t.As, "h2")
            .AddChildContent("Title"));

        Assert.Empty(cut.FindAll("h3"));
        Assert.Equal("Title", cut.Find("h2").TextContent);
    }

    [Fact]
    public void Render_CardTitleAsDiv_RendersDiv()
    {
        var cut = RenderComponent<CardTitle>(p => p
            .Add(t => t.As, "div")
            .AddChildContent("Title"));

        Assert.Empty(cut.FindAll("h3"));
        var title = cut.Find("div");
        Assert.Equal("Title", title.TextContent);
        Assert.Contains("font-semibold", title.ClassList);
    }

    [Fact]
    public void Render_CardTitleClass_ReplacesLeadingNone()
    {
        var cut = RenderComponent<CardTitle>(p => p.Add(t => t.Class, "leading-tight"));

        var classes = cut.Find("h3").ClassList;
        Assert.Contains("leading-tight", classes);
        Assert.DoesNotContain("leading-none", classes);
    }

    [Fact]
    public void Render_CardTitleUnmatchedId_FlowsToTitleElement()
    {
        var cut = RenderComponent<CardTitle>(p => p.AddUnmatched("id", "card-title"));

        Assert.Equal("card-title", cut.Find("h3").Id);
    }

    [Fact]
    public void Render_CardDescription_IsParagraphWithBaseClasses()
    {
        var cut = RenderComponent<CardDescription>(p => p.AddChildContent("Details"));

        var description = cut.Find("p");
        Assert.Equal("Details", description.TextContent);
        Assert.Contains("text-sm", description.ClassList);
        Assert.Contains("text-muted-foreground", description.ClassList);
    }

    [Fact]
    public void Render_CardContent_IsDivWithBaseClasses()
    {
        var cut = RenderComponent<CardContent>(_ => { });

        var root = cut.Find("div");
        Assert.Contains("p-6", root.ClassList);
        Assert.Contains("pt-0", root.ClassList);
    }

    [Fact]
    public void Render_CardContentClassPt6_KeepsP6AndReplacesPt0()
    {
        var cut = RenderComponent<CardContent>(p => p.Add(c => c.Class, "pt-6"));

        var classes = cut.Find("div").ClassList;
        Assert.Contains("p-6", classes);
        Assert.Contains("pt-6", classes);
        Assert.DoesNotContain("pt-0", classes);
    }

    [Fact]
    public void Render_CardFooter_IsFlexDivWithBaseClasses()
    {
        var cut = RenderComponent<CardFooter>(_ => { });

        var root = cut.Find("div");
        Assert.Contains("flex", root.ClassList);
        Assert.Contains("items-center", root.ClassList);
        Assert.Contains("p-6", root.ClassList);
        Assert.Contains("pt-0", root.ClassList);
    }

    [Fact]
    public void Render_CardFooterClassP4_DropsP6AndPt0()
    {
        var cut = RenderComponent<CardFooter>(p => p.Add(f => f.Class, "p-4"));

        var classes = cut.Find("div").ClassList;
        Assert.Contains("p-4", classes);
        Assert.DoesNotContain("p-6", classes);
        Assert.DoesNotContain("pt-0", classes);
    }

    [Fact]
    public void Render_ComposedCard_RendersNestedChildrenInOrder()
    {
        var cut = RenderComponent<Card>(card => card.AddChildContent<CardHeader>(header => header
                .AddChildContent<CardTitle>(title => title.AddChildContent("Title"))
                .AddChildContent<CardDescription>(description => description.AddChildContent("Description")))
            .AddChildContent<CardContent>(content => content.AddChildContent("Content"))
            .AddChildContent<CardFooter>(footer => footer.AddChildContent("Footer")));

        var root = cut.Find("div");
        var sections = root.Children;
        Assert.Equal(3, sections.Length);

        var header = sections[0];
        Assert.Contains("space-y-1.5", header.ClassList);
        Assert.Equal("H3", header.Children[0].TagName);
        Assert.Equal("Title", header.Children[0].TextContent);
        Assert.Equal("P", header.Children[1].TagName);
        Assert.Equal("Description", header.Children[1].TextContent);

        Assert.Contains("pt-0", sections[1].ClassList);
        Assert.Equal("Content", sections[1].TextContent);

        Assert.Contains("items-center", sections[2].ClassList);
        Assert.Equal("Footer", sections[2].TextContent);
    }
}
