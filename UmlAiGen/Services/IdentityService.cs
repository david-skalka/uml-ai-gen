namespace UmlAiGen.Services;

public class IdentityService
{
    public string? Token { get; private set; }

    private string? Login { get; set; }

    public string? Role { get; private set; }

    public bool IsAuthenticated =>
        !string.IsNullOrEmpty(Token) &&
        !string.IsNullOrEmpty(Login);

    public void Set(string token, string login, string role)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        ArgumentException.ThrowIfNullOrWhiteSpace(login);
        ArgumentException.ThrowIfNullOrWhiteSpace(role);

        Token = token;
        Login = login;
        Role = role;
    }

    public void Clear()
    {
        Token = null;
        Login = null;
        Role = null;
    }
}