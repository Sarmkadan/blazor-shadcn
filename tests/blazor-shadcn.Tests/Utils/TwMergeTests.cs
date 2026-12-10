using BlazorShadcn.Utils;

namespace BlazorShadcn.Tests.Utils;

public class TwMergeTests
{
    [Theory]
    [InlineData("px-2 py-1 px-4", "py-1 px-4")]
    [InlineData("p-2 px-4", "p-2 px-4")]
    [InlineData("px-4 p-2", "p-2")]
    [InlineData("mt-2 m-0", "m-0")]
    [InlineData("m-0 mt-2", "m-0 mt-2")]
    [InlineData("text-sm text-lg", "text-lg")]
    [InlineData("text-sm text-red-500", "text-sm text-red-500")]
    [InlineData("text-red-500 text-primary", "text-primary")]
    [InlineData("font-medium font-bold", "font-bold")]
    [InlineData("bg-primary/90 bg-destructive", "bg-destructive")]
    [InlineData("hover:bg-primary hover:bg-secondary", "hover:bg-secondary")]
    [InlineData("hover:bg-primary bg-secondary", "hover:bg-primary bg-secondary")]
    [InlineData("bg-[#fff] bg-[rgb(0_0_0/50%)]", "bg-[rgb(0_0_0/50%)]")]
    [InlineData("bg-gradient-to-r bg-gradient-to-l", "bg-gradient-to-l")]
    [InlineData("bg-gradient-to-r bg-primary", "bg-gradient-to-r bg-primary")]
    [InlineData("bg-radial bg-conic", "bg-conic")]
    [InlineData("bg-[url(/a.png)] bg-[url(/b.png)]", "bg-[url(/b.png)]")]
    [InlineData("bg-[url(/a.png)] bg-[#fff]", "bg-[url(/a.png)] bg-[#fff]")]
    [InlineData("bg-[linear-gradient(red,blue)] bg-primary", "bg-[linear-gradient(red,blue)] bg-primary")]
    [InlineData("bg-cover bg-contain", "bg-contain")]
    [InlineData("bg-cover bg-primary", "bg-cover bg-primary")]
    [InlineData("bg-[length:200px] bg-cover", "bg-cover")]
    [InlineData("bg-[length:200px] bg-[#fff]", "bg-[length:200px] bg-[#fff]")]
    [InlineData("bg-center bg-top", "bg-top")]
    [InlineData("bg-center bg-muted", "bg-center bg-muted")]
    [InlineData("bg-left-top bg-center", "bg-center")]
    [InlineData("bg-[position:left_top] bg-center", "bg-center")]
    [InlineData("bg-repeat bg-no-repeat", "bg-no-repeat")]
    [InlineData("bg-no-repeat bg-primary", "bg-no-repeat bg-primary")]
    [InlineData("bg-fixed bg-local", "bg-local")]
    [InlineData("bg-fixed bg-primary", "bg-fixed bg-primary")]
    [InlineData("bg-clip-text bg-clip-border", "bg-clip-border")]
    [InlineData("bg-clip-text bg-primary", "bg-clip-text bg-primary")]
    [InlineData("bg-origin-border bg-origin-content", "bg-origin-content")]
    [InlineData("bg-origin-border bg-cover", "bg-origin-border bg-cover")]
    [InlineData("bg-blend-multiply bg-blend-screen", "bg-blend-screen")]
    [InlineData("bg-blend-multiply bg-primary", "bg-blend-multiply bg-primary")]
    [InlineData("bg-cover bg-center bg-no-repeat bg-muted", "bg-cover bg-center bg-no-repeat bg-muted")]
    [InlineData("md:hover:px-2 hover:md:px-4", "hover:md:px-4")]
    [InlineData("w-4 w-[32px]", "w-[32px]")]
    [InlineData("h-9 w-9 size-4", "size-4")]
    [InlineData("flex inline-flex", "inline-flex")]
    [InlineData("flex flex-1", "flex flex-1")]
    [InlineData("flex-1 flex-auto", "flex-auto")]
    [InlineData("flex-1 flex-shrink-0", "flex-1 flex-shrink-0")]
    [InlineData("flex-shrink flex-shrink-0", "flex-shrink-0")]
    [InlineData("flex-grow grow-0", "grow-0")]
    [InlineData("shrink-0 shrink", "shrink")]
    [InlineData("basis-1/2 basis-full", "basis-full")]
    [InlineData("block hidden", "hidden")]
    [InlineData("absolute relative", "relative")]
    [InlineData("rounded-md rounded-lg", "rounded-lg")]
    [InlineData("rounded-t-md rounded-lg", "rounded-lg")]
    [InlineData("rounded-lg rounded-t-md", "rounded-lg rounded-t-md")]
    [InlineData("border border-2", "border-2")]
    [InlineData("border border-input", "border border-input")]
    [InlineData("shadow shadow-sm", "shadow-sm")]
    [InlineData("ring-1 ring-2", "ring-2")]
    [InlineData("!px-2 px-4", "!px-2 px-4")]
    [InlineData("-mt-2 mt-4", "mt-4")]
    [InlineData("h-9 px-4 py-2 h-8 px-3", "py-2 h-8 px-3")]
    [InlineData("", "")]
    [InlineData("   ", "")]
    [InlineData("foo bar foo", "bar foo")]
    [InlineData("[&_svg]:size-4 [&_svg]:size-5", "[&_svg]:size-5")]
    [InlineData("text-sm text-[length:var(--fs)]", "text-[length:var(--fs)]")]
    [InlineData("text-[length:var(--fs)] text-sm", "text-sm")]
    [InlineData("text-red-500 text-[length:var(--fs)]", "text-red-500 text-[length:var(--fs)]")]
    [InlineData("text-[length:var(--fs)] text-red-500", "text-[length:var(--fs)] text-red-500")]
    [InlineData("text-[length:var(--fs)] text-[length:var(--fs2)]", "text-[length:var(--fs2)]")]
    [InlineData("text-sm text-[clamp(1rem,2vw,2rem)]", "text-[clamp(1rem,2vw,2rem)]")]
    [InlineData("text-red-500 text-[clamp(1rem,2vw,2rem)]", "text-red-500 text-[clamp(1rem,2vw,2rem)]")]
    [InlineData("text-[min(4vw,2rem)] text-red-500", "text-[min(4vw,2rem)] text-red-500")]
    [InlineData("text-lg text-[min(4vw,2rem)]", "text-[min(4vw,2rem)]")]
    [InlineData("text-red-500 text-[max(1rem,3vw)]", "text-red-500 text-[max(1rem,3vw)]")]
    [InlineData("text-red-500 text-[color:var(--fg)]", "text-[color:var(--fg)]")]
    [InlineData("border-red-500 border-[length:var(--w)]", "border-red-500 border-[length:var(--w)]")]
    [InlineData("border-[length:var(--w)] border-primary", "border-[length:var(--w)] border-primary")]
    [InlineData("border-[length:var(--w)] border-[length:var(--w2)]", "border-[length:var(--w2)]")]
    [InlineData("border-[length:var(--w)] border-2", "border-2")]
    [InlineData("ring-[length:var(--w)] ring-red-500", "ring-[length:var(--w)] ring-red-500")]
    [InlineData("ring-red-500 ring-[length:var(--w)]", "ring-red-500 ring-[length:var(--w)]")]
    [InlineData("ring-2 ring-[length:var(--w)]", "ring-[length:var(--w)]")]
    [InlineData("ring-offset-[length:var(--w)] ring-offset-red-500", "ring-offset-[length:var(--w)] ring-offset-red-500")]
    [InlineData("text-red-500 text-[2dvh]", "text-red-500 text-[2dvh]")]
    public void TwMerge_ParityCases_MatchTailwindMerge(string input, string expected)
    {
        Assert.Equal(expected, ClassNames.TwMerge(input));
    }

    [Fact]
    public void TwMerge_UnknownUtilities_ArePreservedInOrder()
    {
        // Unrecognized utilities have no conflict group, so they are never dropped for conflicts and keep their position.
        Assert.Equal("foo bar px-4 baz", ClassNames.TwMerge("foo px-2 bar px-4 baz"));
    }

    [Fact]
    public void TwMerge_IsIdempotent()
    {
        const string button =
            "inline-flex items-center justify-center gap-2 whitespace-nowrap rounded-md text-sm font-medium " +
            "transition-colors focus-visible:outline-none focus-visible:ring-1 focus-visible:ring-ring " +
            "disabled:pointer-events-none disabled:opacity-50 [&_svg]:pointer-events-none [&_svg]:size-4 " +
            "[&_svg]:shrink-0 bg-primary text-primary-foreground hover:bg-primary/90 h-9 px-4 py-2 " +
            "has-[>svg]:px-3 px-2 bg-destructive text-sm text-lg";

        var once = ClassNames.TwMerge(button);
        var twice = ClassNames.TwMerge(once);

        Assert.Equal(once, twice);
    }
}
