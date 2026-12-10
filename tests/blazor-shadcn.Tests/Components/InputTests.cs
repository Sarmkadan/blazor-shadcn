using BlazorShadcn.Components;
using Microsoft.AspNetCore.Components;

namespace BlazorShadcn.Tests.Components;

/// <summary>
/// Component tests for <see cref="Input"/>, rendered with bUnit.
/// </summary>
public sealed class InputTests : TestContext
{
    [Fact]
    public void Change_DefaultMode_UpdatesValueAndRaisesValueChanged()
    {
        string? raised = null;
        var cut = RenderComponent<Input>(p => p
            .Add(i => i.Value, "old")
            .Add(i => i.ValueChanged, v => raised = v));

        cut.Find("input").Change("new");

        Assert.Equal("new", raised);
        Assert.Equal("new", cut.Instance.Value);
    }

    [Fact]
    public void Input_UpdateOnInputMode_UpdatesValueAndRaisesValueChanged()
    {
        string? raised = null;
        var cut = RenderComponent<Input>(p => p
            .Add(i => i.UpdateOnInput, true)
            .Add(i => i.ValueChanged, v => raised = v));

        cut.Find("input").Input("typed");

        Assert.Equal("typed", raised);
        Assert.Equal("typed", cut.Instance.Value);
    }

    [Fact]
    public void Input_DefaultMode_HasNoOninputHandler()
    {
        var raisedCount = 0;
        var cut = RenderComponent<Input>(p => p
            .Add(i => i.ValueChanged, _ => raisedCount++));

        Assert.Throws<MissingEventHandlerException>(() => cut.Find("input").Input("typed"));
        Assert.Equal(0, raisedCount);
        Assert.Null(cut.Instance.Value);
    }

    [Fact]
    public void Change_NullToEmptyString_DoesNotRaiseValueChanged()
    {
        var raisedCount = 0;
        var cut = RenderComponent<Input>(p => p
            .Add(i => i.Value, null)
            .Add(i => i.ValueChanged, _ => raisedCount++));

        cut.Find("input").Change("");

        Assert.Equal(0, raisedCount);
    }

    [Fact]
    public void Change_ConsumerOnchangeViaAddUnmatched_IsInvokedAndValueChangedStillFires()
    {
        var events = new List<string>();
        var cut = RenderComponent<Input>(p => p
            .Add(i => i.ValueChanged, _ => events.Add("valueChanged"))
            .AddUnmatched("onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, (ChangeEventArgs _) => events.Add("consumer"))));

        cut.Find("input").Change("new");

        Assert.Equal(2, events.Count);
        Assert.Equal("valueChanged", events[0]);
        Assert.Equal("consumer", events[1]);
    }

    [Fact]
    public void Input_ConsumerOninputInDefaultMode_IsStillInvoked()
    {
        var received = new List<string?>();
        var cut = RenderComponent<Input>(p => p
            .AddUnmatched("oninput", EventCallback.Factory.Create<ChangeEventArgs>(this, (ChangeEventArgs e) => received.Add(e.Value?.ToString()))));

        cut.Find("input").Input("typed");

        Assert.Single(received);
        Assert.Equal("typed", received[0]);
    }
}
