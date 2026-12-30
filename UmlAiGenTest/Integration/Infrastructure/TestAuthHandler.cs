using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace UmlAiGenTest.Integration.Infrastructure;

public class TestAuthHandlerUserProvider
{
    private string[] _roles = [];
    private string _userName = string.Empty;

    public void SetUser(string userName, string[] roles)
    {
        _userName = userName;
        _roles = roles;
    }

    public string GetUserName() => _userName;

    public string[] GetRoles() => _roles;
}

// Registered by authentication DI in CustomWebApplicationFactory.
// ReSharper disable once ClassNeverInstantiated.Global
public class TestAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    TestAuthHandlerUserProvider userProvider)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "Test";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (string.IsNullOrEmpty(userProvider.GetUserName()))
            return Task.FromResult(AuthenticateResult.NoResult());

        Claim[] claims =
        [
            new(ClaimTypes.Name, userProvider.GetUserName()),
            ..userProvider.GetRoles().Select(r => new Claim(ClaimTypes.Role, r))
        ];

        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal, SchemeName)));
    }
}
