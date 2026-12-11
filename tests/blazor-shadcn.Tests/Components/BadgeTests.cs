using BlazorShadcn.Components;

namespace BlazorShadcn.Tests.Components;

/// <summary>
/// Component tests for <see cref="Badge"/>, rendered with bUnit.
/// </summary>
public sealed class BadgeTests : TestContext
{
    [Fact]
    public void Render_EveryVariant_HasDistinctiveClass()
    {
        // A missing entry for a new BadgeVariant member throws KeyNotFoundException, failing this test.
        var distinctiveClass = new Dictionary<BadgeVariant, string>
        {
            [BadgeVariant.Default] = "bg-primary",
            [BadgeVariant.Secondary] = "bg-secondary",
            [BadgeVariant.Destructive] = "bg-destructive",
            [BadgeVariant.Outline] = "text-foreground",
        };

        foreach (var variant in Enum.GetValues<BadgeVariant>())
        {
            var cut = RenderComponent<Badge>(p => p.Add(b => b.Variant, variant));

            var classes = cut.Find("div").ClassList;
            Assert.True(
                classes.Contains(distinctiveClass[variant]),
                $"Variant {variant} should render '{distinctiveClass[variant]}'.");
        }
    }

    [Fact]
    public void Render_OutlineVariant_DoesNotContainPrimaryBackground()
    {
        var cut = RenderComponent<Badge>(p => p.Add(b => b.Variant, BadgeVariant.Outline));

        Assert.DoesNotContain("bg-primary", cut.Find("div").ClassList);
    }

    [Fact]
    public void BadgeClasses_ReturnsSameClassStringAsComponent()
    {
        foreach (var variant in Enum.GetValues<BadgeVariant>())
        {
            var cut = RenderComponent<Badge>(p => p.Add(b => b.Variant, variant));

            Assert.Equal(Badge.BadgeClasses(variant), cut.Find("div").ClassName);
        }
    }

    [Fact]
    public void BadgeClasses_ClassNameWinsConflicts()
    {
        var classes = Badge.BadgeClasses(BadgeVariant.Default, "px-4").Split(' ');

        Assert.Contains("px-4", classes);
        Assert.DoesNotContain("px-2.5", classes);
    }

    [Fact]
    public void Render_SplattedId_ReachesRootDiv()
    {
        var cut = RenderComponent<Badge>(p => p.AddUnmatched("id", "status-badge"));

        Assert.Equal("status-badge", cut.Find("div").Id);
    }
}
