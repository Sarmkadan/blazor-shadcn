using Microsoft.AspNetCore.Components;

namespace BlazorShadcn.Components;

/// <summary>
/// A login card with email and password fields and a submit button. Port of the shadcn/ui <c>login-01</c> block.
/// </summary>
/// <remarks>
/// The form never posts the page: submitting calls <see cref="OnSubmit"/> with the current values.
/// While <see cref="OnSubmit"/> is running, the fields and the button are disabled, so a double submit is ignored.
/// </remarks>
public partial class LoginForm : ShadcnComponentBase
{
    private readonly string _idPrefix = "login-" + Guid.NewGuid().ToString("N")[..8];
    private string? _email;
    private string? _password;
    private bool _busy;

    /// <summary>Heading of the card. Defaults to the shadcn <c>login-01</c> heading.</summary>
    [Parameter]
    public string Title { get; set; } = "Login to your account";

    /// <summary>Text under the heading. Defaults to the shadcn <c>login-01</c> description.</summary>
    [Parameter]
    public string Description { get; set; } = "Enter your email below to login to your account.";

    /// <summary>Raised when the form is submitted, with the email and password as they are at that moment.</summary>
    [Parameter]
    public EventCallback<LoginFormModel> OnSubmit { get; set; }

    /// <summary>Disables the email field, the password field and the button. The form also disables itself while <see cref="OnSubmit"/> runs.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    private bool IsDisabled => Disabled || _busy;

    private string EmailId => _idPrefix + "-email";

    private string PasswordId => _idPrefix + "-password";

    private async Task HandleSubmitAsync()
    {
        if (IsDisabled)
        {
            return;
        }

        _busy = true;
        StateHasChanged();
        try
        {
            await OnSubmit.InvokeAsync(new LoginFormModel(_email ?? string.Empty, _password ?? string.Empty));
        }
        finally
        {
            _busy = false;
        }
    }
}
