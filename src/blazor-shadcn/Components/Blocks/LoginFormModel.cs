namespace BlazorShadcn.Components;

/// <summary>
/// Values submitted by <see cref="LoginForm"/>. Both fields are empty strings, never <see langword="null"/>, when the user left them blank.
/// </summary>
/// <param name="Email">Text of the email field, as typed (not trimmed or validated).</param>
/// <param name="Password">Text of the password field, as typed.</param>
public sealed record LoginFormModel(string Email, string Password);
