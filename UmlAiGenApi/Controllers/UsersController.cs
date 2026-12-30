using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UmlAiGenApi.Models;
using UmlAiGenApi.Options;
using UmlAiGenApi.Services;

namespace UmlAiGenApi.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController(
    ApplicationDbContext db,
    UserService userService,
    IOptions<UserSettings> userSettings) : ControllerBase
{
    private static readonly string[] OldPasswordIncorrectError = ["Old password is incorrect"];
    private static readonly string[] PasswordMismatchError = ["New password and confirmation do not match"];

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<User>>> GetAll()
    {
        return await db.Users
            .AsNoTracking()
            .OrderBy(x => x.Login)
            .Select(x => new User
            {
                Id = x.Id,
                Login = x.Login,
                Role = x.Role,
                Password = ""
            })
            .ToListAsync();
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<User>> Create([FromBody] User request)
    {
        db.Users.Add(new User
        {
            Login = request.Login,
            Password = UserService.Hash(request.Password, userSettings.Value.Salt),
            Role = request.Role
        });
        await db.SaveChangesAsync();
        var created = await db.Users.AsNoTracking().Where(x => x.Login == request.Login).SingleAsync();
        return CreatedAtAction(nameof(Create), new { id = created.Id }, new User
        {
            Id = created.Id,
            Login = created.Login,
            Role = created.Role,
            Password = ""
        });
    }

    [HttpPut]
    [Authorize(Roles = "Admin")]
    public async Task<User> Update([FromBody] User request)
    {
        var item = await db.Users.Where(x => x.Id == request.Id).SingleAsync();
        item.Login = request.Login;
        item.Role = request.Role;
        if (request.Password != "")
            item.Password = UserService.Hash(request.Password, userSettings.Value.Salt);
        await db.SaveChangesAsync();
        return new User
        {
            Id = item.Id,
            Login = item.Login,
            Role = item.Role,
            Password = ""
        };
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await db.Users.Where(x => x.Id == id).ExecuteDeleteAsync();
        return NoContent();
    }

    [HttpPost("change-password")]
    [Authorize]
    public IActionResult ChangePassword(ChangePasswordRequest request)
    {
        var user = db.Users.Single(x => x.Login == User.Identity!.Name);

        if (userService.Validate(user.Login, request.OldPassword) == null)
            return BadRequest(new { errors = new { OldPassword = OldPasswordIncorrectError } });

        if (request.NewPassword != request.ConfirmNewPassword)
            return BadRequest(new { errors = new { ConfirmNewPassword = PasswordMismatchError } });

        userService.ChangePassword(user.Id, request.NewPassword);

        return Ok();
    }
}

public class ChangePasswordRequest
{
    // ReSharper disable AutoPropertyCanBeMadeGetOnly.Global
    [Required] public string OldPassword { get; set; } = string.Empty;
    [Required] [MinLength(8)] public string NewPassword { get; set; } = string.Empty;
    [Required] public string ConfirmNewPassword { get; set; } = string.Empty;
    // ReSharper restore AutoPropertyCanBeMadeGetOnly.Global
}