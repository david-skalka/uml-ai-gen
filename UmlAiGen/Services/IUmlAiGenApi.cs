using Refit;

namespace UmlAiGen.Services;

public interface IUmlAiGenApi
{
    [Post("/api/Auth/login")]
    Task<LoginResponseDto> LoginAsync([Body] LoginRequestDto body);


    [Get("/api/users")]
    Task<List<UserDto>> UsersGetAllAsync();

    [Post("/api/users")]
    Task<UserDto> UsersCreateAsync([Body] UserDto request);

    [Put("/api/users")]
    Task<UserDto> UsersUpdateAsync([Body] UserDto request);

    [Delete("/api/users/{id}")]
    Task UsersDeleteAsync(int id);

    [Post("/api/users/change-password")]
    Task ChangePasswordAsync([Body] ChangePasswordRequestDto request);

    [Get("/api/todo-lists")]
    Task<List<TodoListDto>> TodoListsGetAllAsync();

    [Post("/api/todo-lists")]
    Task<TodoListDto> TodoListsCreateAsync([Body] TodoListDto request);

    [Put("/api/todo-lists")]
    Task<TodoListDto> TodoListsUpdateAsync([Body] TodoListDto request);

    [Delete("/api/todo-lists/{id}")]
    Task TodoListsDeleteAsync(int id);

    [Post("/api/todo-lists/group-by-name")]
    Task<List<GroupByNameOutputDto>> TodoListsGroupByNameAsync([Body] GroupByNameInputDto request);

    [Get("/api/alarms")]
    Task<List<AlarmDto>> AlarmsGetAllAsync();

    [Post("/api/alarms")]
    Task<AlarmDto> AlarmsCreateAsync([Body] AlarmDto request);

    [Put("/api/alarms")]
    Task<AlarmDto> AlarmsUpdateAsync([Body] AlarmDto request);

    [Delete("/api/alarms/{id}")]
    Task AlarmsDeleteAsync(int id);

    [Get("/api/gallery")]
    Task<List<GalleryItemDto>> GalleryGetAllAsync();
}