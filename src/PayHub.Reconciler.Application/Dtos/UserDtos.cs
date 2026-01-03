namespace PayHub.Reconciler.Application.Dtos;

public record CreateUserDto(string Name, string Email);

public record UpdateUserDto(Guid Id, string Name, string Email);

public record UserDto(Guid Id, string Name, string Email, DateTimeOffset DateCreated, DateTimeOffset DateModified);
