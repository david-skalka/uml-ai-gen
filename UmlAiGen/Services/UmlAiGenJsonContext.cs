using System.Text.Json.Serialization;

namespace UmlAiGen.Services;

[JsonSourceGenerationOptions(
    PropertyNameCaseInsensitive = true,
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(List<TodoListDto>))]
[JsonSerializable(typeof(TodoListDto))]
[JsonSerializable(typeof(List<AlarmDto>))]
[JsonSerializable(typeof(AlarmDto))]
[JsonSerializable(typeof(List<GalleryItemDto>))]
[JsonSerializable(typeof(GalleryItemDto))]
[JsonSerializable(typeof(List<GroupByNameOutputDto>))]
[JsonSerializable(typeof(GroupByNameInputDto))]
[JsonSerializable(typeof(LoginRequestDto))]
[JsonSerializable(typeof(LoginResponseDto))]
[JsonSerializable(typeof(List<UserDto>))]
[JsonSerializable(typeof(UserDto))]
[JsonSerializable(typeof(ChangePasswordRequestDto))]
public partial class UmlAiGenJsonContext : JsonSerializerContext;