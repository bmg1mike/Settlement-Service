namespace PayHub.Reconciler.Application.Queries.Users;

public record GetUserByIdQuery(Guid Id) : IRequest<Result<User>>;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<User>>
{
    private readonly IUserRepository _userRepository;

    public GetUserByIdQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<User>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (user == null)
        {
            return Result<User>.Failure($"User with ID '{request.Id}' not found");
        }

        return Result<User>.Success(user);
    }
}
