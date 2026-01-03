namespace PayHub.Reconciler.Application.Commands.Users;

public record CreateUserCommand(string Name, string Email) : IRequest<Result<User>>;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<User>>
{
    private readonly IUserRepository _userRepository;

    public CreateUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<User>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Check if email already exists
        var existingUser = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (existingUser is not null)
        {
            return Result<User>.Failure($"User with email '{request.Email}' already exists");
        }

        // Validate input
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result<User>.Failure("Name is required");
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return Result<User>.Failure("Email is required");
        }

        var user = new User(request.Name, request.Email);
        var createdUser = await _userRepository.CreateAsync(user, cancellationToken);
        
        return Result<User>.Success(createdUser);
    }
}
