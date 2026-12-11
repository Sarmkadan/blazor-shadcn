using BlazorShadcn.Components;
using Microsoft.AspNetCore.Components;

namespace BlazorShadcn.Tests.Components;

/// <summary>
/// Component tests for <see cref="LoginForm"/>, rendered with bUnit.
/// </summary>
public sealed class LoginFormTests : TestContext
{
    [Fact]
    public void Render_LabelFor_MatchesInputIds()
    {
        var cut = RenderComponent<LoginForm>();

        var labels = cut.FindAll("label").ToDictionary(l => l.TextContent.Trim(), l => l.GetAttribute("for"));
        Assert.Equal(cut.Find("input[type=email]").Id, labels["Email"]);
        Assert.Equal(cut.Find("input[type=password]").Id, labels["Password"]);
    }

    [Fact]
    public void Submit_AfterTyping_RaisesOnSubmitWithBothValues()
    {
        LoginFormModel? submitted = null;
        var cut = RenderComponent<LoginForm>(p => p
            .Add(f => f.OnSubmit, model => submitted = model));

        cut.Find("input[type=email]").Input("user@example.com");
        cut.Find("input[type=password]").Input("s3cret");
        cut.Find("form").Submit();

        Assert.Equal(new LoginFormModel("user@example.com", "s3cret"), submitted);
    }

    [Fact]
    public void Submit_WithoutTyping_RaisesOnSubmitWithEmptyValues()
    {
        LoginFormModel? submitted = null;
        var cut = RenderComponent<LoginForm>(p => p
            .Add(f => f.OnSubmit, model => submitted = model));

        cut.Find("form").Submit();

        Assert.Equal(new LoginFormModel(string.Empty, string.Empty), submitted);
    }

    [Fact]
    public void Render_Disabled_DisablesInputsAndButton()
    {
        var cut = RenderComponent<LoginForm>(p => p.Add(f => f.Disabled, true));

        var controls = cut.FindAll("input, button");
        Assert.Equal(3, controls.Count);
        Assert.All(controls, control => Assert.True(control.HasAttribute("disabled")));
    }

    [Fact]
    public void Render_NotDisabled_EnablesInputsAndButton()
    {
        var cut = RenderComponent<LoginForm>();

        var controls = cut.FindAll("input, button");
        Assert.Equal(3, controls.Count);
        Assert.All(controls, control => Assert.False(control.HasAttribute("disabled")));
    }

    [Fact]
    public void Render_ClassParameter_IsMergedOnRoot()
    {
        var cut = RenderComponent<LoginForm>(p => p.Add(f => f.Class, "max-w-sm"));

        var root = cut.Find("div");
        Assert.Contains("max-w-sm", root.ClassList);
        Assert.Contains("rounded-xl", root.ClassList);
    }

    [Fact]
    public void Render_SplattedClass_IsMergedOnRoot()
    {
        var cut = RenderComponent<LoginForm>(p => p.AddUnmatched("class", "max-w-sm"));

        var root = cut.Find("div");
        Assert.Contains("max-w-sm", root.ClassList);
        Assert.Contains("rounded-xl", root.ClassList);
    }
}
