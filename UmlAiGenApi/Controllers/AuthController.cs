using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using UmlAiGenApi.Options;
using UmlAiGenApi.Services;

namespace UmlAiGenApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(UserService users, IOptions<JwtOptions> jwt) : ControllerBase
{
    private readonly JwtOptions _jwt = jwt.Value;

    [HttpPost("login")]
    [AllowAnonymous]
    public ActionResult<LoginResponse> Login([FromBody] LoginRequest req)
    {
        var user = users.Validate(req.Login, req.Password);
        if (user is null)
            return Unauthorized(new { message = "Invalid credentials" });

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Login),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            _jwt.Issuer,
            _jwt.Audience,
            claims,
            expires: DateTime.UtcNow.AddMinutes(_jwt.ExpireMinutes),
            signingCredentials: credentials);

        return new LoginResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            user.Login,
            user.Role);
    }

    [HttpGet("me")]
    [Authorize]
    public IActionResult Me()
    {
        return Ok(new
        {
            user = User.Identity?.Name,
            roles = User.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value)
        });
    }
}

public class LoginRequest
{
    // ReSharper disable AutoPropertyCanBeMadeGetOnly.Global
    [Required] public string Login { get; set; } = "";

    [Required] public string Password { get; set; } = "";
    // ReSharper restore AutoPropertyCanBeMadeGetOnly.Global
}

// ReSharper disable NotAccessedPositionalProperty.Global — JSON response DTO
public record LoginResponse(string Token, string Login, string Role);