using Microsoft.EntityFrameworkCore;
using UserService.Contract.Services.User.Queries;
using UserService.Contract.Services.User.Responses;

namespace UserService.Application.UseCases.V1.Queries.User;

public sealed class GetInfoUserByIdQueryHandler
    : IQueryHandler<GetInfoUserByIdQuery, Success<GetInfoUserResponse>>
{
    private readonly ApplicationDbContext _context;

    public GetInfoUserByIdQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Success<GetInfoUserResponse>>> Handle
        (GetInfoUserByIdQuery query, CancellationToken cancellationToken)
    {
        var userEntity = await GetInfoUserByIdAsync(query.UserId);

        var userDto = userEntity.Adapt<UserDto>();

        var response = new GetInfoUserResponse(userDto);

        return Result.Success(new Success<GetInfoUserResponse>("", "", response));
    }

    private async Task<Domain.Models.User> GetInfoUserByIdAsync(Guid userId)
    {
        var userEntity = await _context.Users
           .FirstOrDefaultAsync(user => user.Id == userId);

        if (userEntity == null)
            throw new UserException.UserNotFoundException();

        if (userEntity.Role == Domain.Enums.RoleType.Patient)
        {
            await _context.Entry(userEntity).Reference(x => x.Patient).LoadAsync();
        }

        if (userEntity.Role == Domain.Enums.RoleType.Doctor)
        {
            await _context.Entry(userEntity).Reference(x => x.Doctor).LoadAsync();
        }

        if (userEntity.Role == Domain.Enums.RoleType.Hospital)
        {
            await _context.Entry(userEntity).Reference(x => x.Hospital).LoadAsync();
        }

        return userEntity;
    }
}
