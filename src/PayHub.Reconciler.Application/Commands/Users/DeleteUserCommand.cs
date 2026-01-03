namespace PayHub.Reconciler.Application.Commands.Users;

public record DeleteUserCommand(Guid Id) : IRequest<Result>;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Result>
{
    private readonly IUserRepository _userRepository;

    public DeleteUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var deleted = await _userRepository.DeleteAsync(request.Id, cancellationToken);
        
        if (!deleted)
        {
            return Result.Failure($"User with ID '{request.Id}' not found");
        }

        return Result.Success();
    }
}
