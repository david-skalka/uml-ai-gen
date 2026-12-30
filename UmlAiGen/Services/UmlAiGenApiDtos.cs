namespace UmlAiGen.Services;

public sealed class LoginRequestDto
{
    public string Login { get; set; } = "";

    public string Password { get; set; } = "";
}

public sealed class LoginResponseDto
{
    public string Token { get; set; } = "";

    public string Login { get; set; } = "";

    public string Role { get; set; } = "";
}

public class TodoListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public bool IsArchived { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AlarmDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateTimeOffset? Time { get; set; }
}

public class GroupByNameInputDto
{
    public bool? IncludeArchived { get; set; }
}

public class GroupByNameOutputDto
{
    public string? Name { get; set; }
    public int? Count { get; set; }
}

public class UserDto
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string Password { get; set; } = "";
    public string Role { get; set; } = "";
}

public class GalleryItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string ImageUrl { get; set; } = "";
}

public class ChangePasswordRequestDto
{
    public string OldPassword { get; set; } = "";
    public string NewPassword { get; set; } = "";
    public string ConfirmNewPassword { get; set; } = "";
}