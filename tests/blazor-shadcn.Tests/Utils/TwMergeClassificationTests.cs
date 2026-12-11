using System.Collections.Generic;
using System.Text;
using BlazorShadcn.Utils;

namespace BlazorShadcn.Tests.Utils;

public class TwMergeClassificationTests
{
    [Theory]
    [InlineData("text-center text-left", "text-left")]
    [InlineData("text-center text-sm text-red-500", "text-center text-sm text-red-500")]
    [InlineData("text-ellipsis text-sm text-red-500", "text-ellipsis text-sm text-red-500")]
    [InlineData("text-sm text-ellipsis text-lg", "text-ellipsis text-lg")]
    [InlineData("text-red-500 text-ellipsis text-primary", "text-ellipsis text-primary")]
    [InlineData("text-sm text-[14px]", "text-[14px]")]
    [InlineData("text-red-500 text-[#fff]", "text-[#fff]")]
    [InlineData("text-sm text-[#fff]", "text-sm text-[#fff]")]
    public void TwMerge_TextUtilities_ResolveByGroup(string input, string expected)
    {
        Assert.Equal(expected, ClassNames.TwMerge(input));
    }

    [Theory]
    [InlineData("font-sans font-mono", "font-mono")]
    [InlineData("font-bold font-mono", "font-bold font-mono")]
    [InlineData("font-bold font-[600]", "font-[600]")]
    [InlineData("font-sans font-[Inter]", "font-[Inter]")]
    public void TwMerge_FontUtilities_ResolveByWeightAndFamily(string input, string expected)
    {
        Assert.Equal(expected, ClassNames.TwMerge(input));
    }

    [Theory]
    [InlineData("border-2 border-dashed border-input", "border-2 border-dashed border-input")]
    [InlineData("border-solid border-dashed", "border-dashed")]
    [InlineData("border-t-2 border", "border")]
    [InlineData("border border-t-2", "border border-t-2")]
    [InlineData("border-x-red-500 border-red-500", "border-red-500")]
    [InlineData("border-2 border-collapse border-4", "border-collapse border-4")]
    [InlineData("border-red-500 border-[3px]", "border-red-500 border-[3px]")]
    [InlineData("border-[3px] border-2", "border-2")]
    [InlineData("border-2 border-[#000]", "border-2 border-[#000]")]
    public void TwMerge_BorderUtilities_ResolveByWidthStyleAndColor(string input, string expected)
    {
        Assert.Equal(expected, ClassNames.TwMerge(input));
    }

    [Theory]
    [InlineData("ring ring-2", "ring-2")]
    [InlineData("ring-2 ring-ring ring-inset", "ring-2 ring-ring ring-inset")]
    [InlineData("ring-offset-2 ring-offset-background", "ring-offset-2 ring-offset-background")]
    [InlineData("ring-offset-2 ring-offset-4", "ring-offset-4")]
    public void TwMerge_RingUtilities_ResolveByWidthAndColor(string input, string expected)
    {
        Assert.Equal(expected, ClassNames.TwMerge(input));
    }

    [Theory]
    [InlineData("shadow-sm shadow-black/50", "shadow-sm shadow-black/50")]
    [InlineData("shadow-lg shadow-none", "shadow-none")]
    [InlineData("shadow shadow-[0_0_4px_red]", "shadow-[0_0_4px_red]")]
    [InlineData("shadow-sm shadow-[#000]", "shadow-sm shadow-[#000]")]
    public void TwMerge_ShadowUtilities_ResolveByScaleAndColor(string input, string expected)
    {
        Assert.Equal(expected, ClassNames.TwMerge(input));
    }

    [Theory]
    [InlineData("top-2 left-2 inset-0", "inset-0")]
    [InlineData("left-2 top-2 inset-x-0", "top-2 inset-x-0")]
    [InlineData("gap-x-2 gap-4", "gap-4")]
    [InlineData("overflow-x-auto overflow-hidden", "overflow-hidden")]
    [InlineData("rounded-tl-md rounded-bl-md rounded-t-lg", "rounded-bl-md rounded-t-lg")]
    public void TwMerge_ShorthandUtilities_RemoveOnlyOverriddenSides(string input, string expected)
    {
        Assert.Equal(expected, ClassNames.TwMerge(input));
    }

    [Theory]
    [InlineData("bg-primary/90 bg-primary/50", "bg-primary/50")]
    [InlineData("w-1/2 w-full", "w-full")]
    [InlineData("px-2! px-4!", "px-4!")]
    [InlineData("px-2! px-4", "px-2! px-4")]
    [InlineData("!px-2 px-2!", "px-2!")]
    [InlineData("-inset-1 inset-0", "inset-0")]
    [InlineData("[&>svg]:hover:px-2 hover:[&>svg]:px-4", "hover:[&>svg]:px-4")]
    [InlineData("dark:md:w-4 md:dark:w-8", "md:dark:w-8")]
    public void TwMerge_ModifiersAndScope_ResolveWithinSameScope(string input, string expected)
    {
        Assert.Equal(expected, ClassNames.TwMerge(input));
    }

    [Fact]
    public void Cn_TabAndNewlineSeparatedInput_SplitsOnAnyWhitespace()
    {
        Assert.Equal("py-1 px-4", ClassNames.Cn("px-2\tpy-1\npx-4"));
    }

    [Fact]
    public void Cn_DeeplyNestedEnumerablesWithBoolsAndNulls_FlattensAndDropsNonStrings()
    {
        var nested = new List<object?>
        {
            null,
            true,
            false,
            new object?[] { "gap-2", null, new List<object?> { "gap-4" } },
        };

        var result = ClassNames.Cn("flex", nested, "items-center");

        Assert.Equal("flex gap-4 items-center", result);
    }

    [Fact]
    public void Cn_StringBuilderAndInt_UsesToString()
    {
        var builder = new StringBuilder("px-2 py-1");

        Assert.Equal("py-1 42 px-4", ClassNames.Cn(builder, 42, "px-4"));
    }
}
