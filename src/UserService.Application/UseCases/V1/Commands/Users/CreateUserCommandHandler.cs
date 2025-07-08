using UserService.Contract.Services.Users;

namespace UserService.Application.UseCases.V1.Commands.Users;

public sealed class CreateUserCommandHandler
    : ICommandHandler<CreateUserCommand, Success>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepositoryBase<Domain.Models.UserInfo, Guid> _userInfoRepo;

    public CreateUserCommandHandler(IUnitOfWork unitOfWork, IRepositoryBase<UserInfo, Guid> userInfoRepo)
    {
        _unitOfWork = unitOfWork;
        _userInfoRepo = userInfoRepo;
    }

    public async Task<Result<Success>> Handle(CreateUserCommand command, CancellationToken cancellationToken)
    {
        var existingUser = await _userInfoRepo.AnyAsync(u => u.Id == command.UserId);

        if (existingUser == true)
            // Saga
            throw new Exception("Tài khoản đã tồn tại");

        var userInfo = UserInfo.Create(true, command.UserId);
        _userInfoRepo.Add(userInfo);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Result.Success(new Success("", ""));
    }
}
