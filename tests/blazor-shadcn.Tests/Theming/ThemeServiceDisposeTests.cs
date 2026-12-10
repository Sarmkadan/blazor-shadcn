using BlazorShadcn.Theming;
using Microsoft.JSInterop;

namespace BlazorShadcn.Tests.Theming;

public class ThemeServiceDisposeTests
{
    [Fact]
    public async Task DisposeAsync_JsDisposeThrowsJSException_DisposesModuleAndBlocksFurtherUse()
    {
        var js = new FakeJSRuntime { DisposeException = new JSException("theme.js dispose failed") };
        var sut = new ThemeService(js);
        await sut.InitializeAsync();
        var module = js.Module!;

        var exception = await Assert.ThrowsAsync<JSException>(() => sut.DisposeAsync().AsTask());

        Assert.Equal("theme.js dispose failed", exception.Message);
        Assert.True(module.IsDisposed);
        await Assert.ThrowsAsync<ObjectDisposedException>(() => sut.InitializeAsync());
    }

    [Fact]
    public async Task DisposeAsync_CalledTwice_SecondCallIsNoOp()
    {
        var js = new FakeJSRuntime();
        var sut = new ThemeService(js);
        await sut.InitializeAsync();

        await sut.DisposeAsync();
        var exception = await Record.ExceptionAsync(() => sut.DisposeAsync().AsTask());

        Assert.Null(exception);
        Assert.Single(js.Calls, call => call.Identifier == "dispose");
    }

    [Fact]
    public async Task InitializeAsync_QueuedBehindDisposeOnGate_ThrowsObjectDisposedForService()
    {
        var barrier = new TaskCompletionSource();
        var js = new FakeJSRuntime { InitBarrier = barrier.Task };
        var sut = new ThemeService(js);

        // The first call holds the gate while its init is held open; dispose queues before the waiter,
        // so the waiter is still parked on the gate when disposal completes.
        var holder = sut.InitializeAsync();
        var dispose = sut.DisposeAsync().AsTask();
        var waiter = sut.InitializeAsync();
        barrier.SetResult();

        await holder;
        await dispose;

        var exception = await Assert.ThrowsAsync<ObjectDisposedException>(() => waiter);
        Assert.Equal(typeof(ThemeService).FullName, exception.ObjectName);
    }
}
