using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Autenticação simulada (sem rede). Aceita credenciais demo ou qualquer e-mail válido + senha não vazia.
/// </summary>
public static class MockAuthService
{
    const string DemoEmail = "demo@vr.app";
    const string DemoPassword = "demo";

    public static async Task<MockAuthResult> SignInAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        await Task.Delay(900, cancellationToken);

        if (string.IsNullOrWhiteSpace(email))
            return MockAuthResult.Fail("Informe o e-mail.");

        if (string.IsNullOrWhiteSpace(password))
            return MockAuthResult.Fail("Informe a senha.");

        if (!email.Contains("@"))
            return MockAuthResult.Fail("E-mail inválido.");

        var displayName = email.Trim();
        if (string.Equals(email.Trim(), DemoEmail, StringComparison.OrdinalIgnoreCase)
            && password == DemoPassword)
            displayName = "Usuário demo";

        return MockAuthResult.Ok(displayName, email.Trim());
    }
}

public readonly struct MockAuthResult
{
    public bool Success { get; }
    public string ErrorMessage { get; }
    public string DisplayName { get; }
    public string Email { get; }

    MockAuthResult(bool success, string error, string displayName, string email)
    {
        Success = success;
        ErrorMessage = error;
        DisplayName = displayName;
        Email = email;
    }

    public static MockAuthResult Ok(string displayName, string email) =>
        new(true, null, displayName, email);

    public static MockAuthResult Fail(string message) =>
        new(false, message, null, null);
}
