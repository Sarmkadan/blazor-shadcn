using Microsoft.Extensions.Options;
using Microsoft.JSInterop;

namespace BlazorShadcn.Theming;

/// <summary>
/// JS-interop implementation of <see cref="IThemeService"/>. Persists the preference in
/// <c>localStorage</c> and toggles the <see cref="ThemeOptions.DarkClass"/> class on <c>&lt;html&gt;</c> through
/// <c>wwwroot/theme.js</c>.
/// </summary>
/// <remarks>
/// Register as scoped (per circuit) or singleton (per WebAssembly app). Call
/// <see cref="InitializeAsync"/> once the component tree is interactive, e.g. from
/// <c>OnAfterRenderAsync(firstRender: true)</c>; during prerendering it is a no-op.
/// <para>
/// <see cref="SetModeAsync"/> and <see cref="ToggleAsync"/> auto-initialize: if
/// <see cref="InitializeAsync"/> has not completed yet they call it first, so the module is imported
/// exactly once and consumers do not need to order the calls themselves.
/// </para>
/// <para>
/// Untrusted JS results are never trusted blindly: an unknown or missing mode falls back to
/// <see cref="ThemeOptions.DefaultMode"/> (<see cref="ThemeMode.System"/> unless configured) and an unknown or missing resolved scheme falls back to
/// <see cref="ThemeMode.Light"/>.
/// </para>
/// </remarks>
public sealed class ThemeService : IThemeService, IAsyncDisposable
{
    /// <summary>The <c>localStorage</c> key used to persist the theme preference.</summary>
    public const string DefaultStorageKey = "blazor-shadcn-theme";

    private readonly IJSRuntime _js;
    private readonly string _modulePath;
    private readonly ThemeJsOptions _jsOptions;
    private readonly ThemeMode _defaultMode;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private IJSObjectReference? _module;
    private DotNetObjectReference<ThemeService>? _dotNetRef;
    private bool _initialized;
    private bool _disposed;

    /// <summary>
    /// Creates a theme service with default options (<c>localStorage</c> key <see cref="DefaultStorageKey"/>,
    /// <see cref="ThemeMode.System"/> default, <c>dark</c> class, <c>./_content/BlazorShadcn/theme.js</c>).
    /// Use this overload when the service is created without DI.
    /// </summary>
    /// <param name="js">The JS runtime used to import <c>theme.js</c> and call its functions.</param>
    /// <exception cref="ArgumentNullException"><paramref name="js"/> is <see langword="null"/>.</exception>
    public ThemeService(IJSRuntime js)
        : this(js, Options.Create(new ThemeOptions()))
    {
    }

    /// <summary>Creates a theme service configured through <paramref name="options"/>.</summary>
    /// <param name="js">The JS runtime used to import <c>theme.js</c> and call its functions.</param>
    /// <param name="options">The theme options; their values are read once, when the service is constructed.</param>
    /// <exception cref="ArgumentNullException"><paramref name="js"/> or <paramref name="options"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><see cref="ThemeOptions.StorageKey"/> is empty or whitespace, or <see cref="ThemeOptions.ModulePath"/> is empty.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="ThemeOptions.DefaultMode"/> is not a defined <see cref="ThemeMode"/> value.</exception>
    public ThemeService(IJSRuntime js, IOptions<ThemeOptions> options)
    {
        ArgumentNullException.ThrowIfNull(js);
        ArgumentNullException.ThrowIfNull(options);

        var value = options.Value;
        ArgumentException.ThrowIfNullOrWhiteSpace(value.StorageKey, nameof(options));
        ArgumentException.ThrowIfNullOrWhiteSpace(value.ModulePath, nameof(options));
        if (!Enum.IsDefined(value.DefaultMode))
        {
            throw new ArgumentOutOfRangeException(nameof(options), value.DefaultMode, "Unknown ThemeMode.");
        }

        _js = js;
        _modulePath = value.ModulePath;
        _defaultMode = value.DefaultMode;
        _jsOptions = new ThemeJsOptions(
            StorageKey: value.StorageKey,
            DefaultMode: ToJsValue(value.DefaultMode),
            DarkClass: value.DarkClass,
            UseColorSchemeAttribute: value.UseColorSchemeAttribute,
            DisableTransitionOnChange: value.DisableTransitionOnChange);
        Mode = _defaultMode;
    }

    /// <inheritdoc />
    /// <remarks>
    /// Before <see cref="InitializeAsync"/> completes this is the configured default; afterwards it is the stored preference.
    /// </remarks>
    public ThemeMode Mode { get; private set; }

    /// <inheritdoc />
    public ThemeMode Resolved { get; private set; } = ThemeMode.Light;

    /// <inheritdoc />
    public event Action<ThemeMode>? ResolvedChanged;

    /// <inheritdoc />
    /// <remarks>
    /// Safe to call repeatedly; only the first successful call talks to JS. Prerendering and a disconnected
    /// circuit are swallowed and leave the defaults in place, so a later call can still initialize.
    /// </remarks>
    /// <exception cref="ObjectDisposedException">The service has been disposed.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        await _gate.WaitAsync(cancellationToken);
        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (_initialized)
            {
                return;
            }

            try
            {
                var module = await GetModuleAsync(cancellationToken);
                _dotNetRef ??= DotNetObjectReference.Create(this);

                var state = await module.InvokeAsync<ThemeState?>("init", cancellationToken, _jsOptions, _dotNetRef);
                ApplyState(ParseMode(state?.Mode), ParseResolved(state?.Resolved));
                _initialized = true;
            }
            catch (InvalidOperationException)
            {
                // Prerendering: JS interop is not available yet. Keep the defaults and wait for the interactive render.
            }
            catch (JSDisconnectedException)
            {
                // The circuit went away before the call completed; nothing to apply to.
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <inheritdoc />
    /// <remarks>
    /// Auto-initializes: if <see cref="InitializeAsync"/> has not completed, it is awaited first.
    /// During prerendering or after the circuit disconnects, the mode is recorded in memory only: <see cref="Mode"/>
    /// changes, <see cref="Resolved"/> does not, and nothing is persisted.
    /// </remarks>
    /// <exception cref="ObjectDisposedException">The service has been disposed.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="mode"/> is not a defined <see cref="ThemeMode"/> value.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
    public async Task SetModeAsync(ThemeMode mode, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (!Enum.IsDefined(mode))
        {
            throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown ThemeMode.");
        }

        await EnsureInitializedAsync(cancellationToken);

        await _gate.WaitAsync(cancellationToken);
        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            await SetModeCoreAsync(mode, cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <inheritdoc />
    /// <remarks>
    /// Auto-initializes, so the toggle is based on the stored scheme rather than the pre-init default. The current
    /// <see cref="Resolved"/> value is read while holding the internal gate, so overlapping calls each flip the
    /// result of the previous one instead of computing the same target.
    /// </remarks>
    /// <exception cref="ObjectDisposedException">The service has been disposed.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
    public async Task ToggleAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        await EnsureInitializedAsync(cancellationToken);

        await _gate.WaitAsync(cancellationToken);
        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            await SetModeCoreAsync(Resolved == ThemeMode.Dark ? ThemeMode.Light : ThemeMode.Dark, cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>
    /// Called by <c>theme.js</c> through a <see cref="DotNetObjectReference{T}"/> when the OS color scheme changes.
    /// </summary>
    /// <remarks>
    /// For JS use only. Do not call this from C# code; use <see cref="SetModeAsync"/> to change the preference.
    /// It is public only because the JS interop requires it.
    /// </remarks>
    /// <param name="isDark">Whether the OS now prefers the dark scheme.</param>
    [JSInvokable]
    public void OnSystemSchemeChanged(bool isDark)
    {
        if (Mode != ThemeMode.System)
        {
            return;
        }

        ApplyState(ThemeMode.System, isDark ? ThemeMode.Dark : ThemeMode.Light);
    }

    /// <summary>
    /// Called by <c>theme.js</c> through a <see cref="DotNetObjectReference{T}"/> when another tab changes the stored preference.
    /// </summary>
    /// <remarks>
    /// For JS use only. Unknown or missing values fall back to <see cref="ThemeOptions.DefaultMode"/> for the mode and
    /// <see cref="ThemeMode.Light"/> for the resolved scheme. Ignored after <see cref="DisposeAsync"/>.
    /// </remarks>
    /// <param name="mode">The stored mode as <c>light</c>, <c>dark</c> or <c>system</c>; <see langword="null"/> when the key was removed.</param>
    /// <param name="resolved">The scheme now applied to the document, <c>light</c> or <c>dark</c>.</param>
    [JSInvokable]
    public void OnStoredModeChanged(string? mode, string? resolved)
    {
        if (_disposed)
        {
            return;
        }

        ApplyState(ParseMode(mode), ParseResolved(resolved));
    }

    /// <summary>Releases the JS module, unsubscribes the OS listener and disposes the .NET callback reference.</summary>
    /// <remarks>
    /// Idempotent. After disposal, <see cref="InitializeAsync"/>, <see cref="SetModeAsync"/> and
    /// <see cref="ToggleAsync"/> throw <see cref="ObjectDisposedException"/>.
    /// </remarks>
    /// <returns>A task that completes when cleanup has finished.</returns>
    /// <exception cref="JSException">The module's <c>dispose</c> call failed with a JS error other than a disconnect. Cleanup still completes and the service stays disposed.</exception>
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        // The gate is deliberately never disposed: a waiter parked in WaitAsync wakes after this method releases it
        // and must still be able to Release it. SemaphoreSlim holds no unmanaged resources unless AvailableWaitHandle is used.
        await _gate.WaitAsync();
        try
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;

            var module = _module;
            try
            {
                if (module is not null)
                {
                    try
                    {
                        await module.InvokeVoidAsync("dispose");
                    }
                    finally
                    {
                        await module.DisposeAsync();
                    }
                }
            }
            catch (JSDisconnectedException)
            {
                // The circuit is already gone, so the module is already unreachable.
            }
            catch (OperationCanceledException)
            {
                // Circuit teardown canceled the interop call; there is nothing left to clean up on the JS side.
            }
            finally
            {
                _module = null;
                _dotNetRef?.Dispose();
                _dotNetRef = null;
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task EnsureInitializedAsync(CancellationToken cancellationToken)
    {
        if (!_initialized)
        {
            await InitializeAsync(cancellationToken);
        }
    }

    // Caller must hold _gate.
    private async Task SetModeCoreAsync(ThemeMode mode, CancellationToken cancellationToken)
    {
        try
        {
            var module = await GetModuleAsync(cancellationToken);
            var resolved = await module.InvokeAsync<string?>("setMode", cancellationToken, _jsOptions, ToJsValue(mode));
            ApplyState(mode, ParseResolved(resolved));
        }
        catch (InvalidOperationException)
        {
            // Prerendering: JS interop is not available yet. Record the request in memory and leave Resolved alone.
            Mode = mode;
        }
        catch (JSDisconnectedException)
        {
            // The circuit went away before the call completed; the preference cannot be persisted.
            Mode = mode;
        }
    }

    private async Task<IJSObjectReference> GetModuleAsync(CancellationToken cancellationToken)
    {
        _module ??= await _js.InvokeAsync<IJSObjectReference>("import", cancellationToken, _modulePath);
        return _module;
    }

    private void ApplyState(ThemeMode mode, ThemeMode resolved)
    {
        Mode = mode;

        if (Resolved == resolved)
        {
            return;
        }

        Resolved = resolved;
        ResolvedChanged?.Invoke(resolved);
    }

    // JS data is untrusted: anything other than a known value falls back to the configured default instead of throwing.
    private ThemeMode ParseMode(string? value) => value switch
    {
        "light" => ThemeMode.Light,
        "dark" => ThemeMode.Dark,
        "system" => ThemeMode.System,
        _ => _defaultMode,
    };

    private static ThemeMode ParseResolved(string? value) =>
        value == "dark" ? ThemeMode.Dark : ThemeMode.Light;

    private static string ToJsValue(ThemeMode mode) => mode switch
    {
        ThemeMode.Light => "light",
        ThemeMode.Dark => "dark",
        _ => "system",
    };

    /// <summary>
    /// Options handed to <c>theme.js</c> <c>init</c> and <c>setMode</c>. Blazor serializes it with camelCase names,
    /// so the JS side reads <c>storageKey</c>, <c>defaultMode</c>, <c>darkClass</c>, <c>useColorSchemeAttribute</c>
    /// and <c>disableTransitionOnChange</c>.
    /// </summary>
    internal sealed record ThemeJsOptions(
        string StorageKey,
        string DefaultMode,
        string DarkClass,
        bool UseColorSchemeAttribute,
        bool DisableTransitionOnChange);

    /// <summary>Shape of the object returned by <c>theme.js</c> <c>init</c>.</summary>
    internal sealed record ThemeState(string? Mode, string? Resolved);
}
